# BankDash

Internal banking dashboard SaaS — full-stack portfolio project demonstrating Clean Architecture, JWT/RBAC, and modern DevOps practices.

## Stack

| Layer | Technology |
|-------|-----------|
| Frontend | React 18 + Vite + TypeScript + Tailwind CSS v4 + shadcn/ui |
| Backend | ASP.NET Core 8 + MediatR (CQRS) + EF Core 8 + PostgreSQL |
| Auth | JWT (15 min, in-memory) + HttpOnly refresh cookie (7 days) |
| Tests | xUnit + NSubstitute + FluentAssertions + Cypress |
| Containers | Docker multi-stage + Docker Compose |
| CI | GitHub Actions (backend-ci, frontend-ci, e2e) |

---

## Architecture

### Backend — 4-layer Clean Architecture

```
BankDash.Domain           ← zero external deps (entities, enums, value objects, interfaces)
  └─ BankDash.Application ← MediatR handlers, FluentValidation, use-case DTOs
       └─ BankDash.Infrastructure ← EF Core, JWT, BCrypt, PostgreSQL
             └─ BankDash.API ← thin controllers, middleware, DI wiring
```

### Frontend — Clean Architecture

```
domain/         ← pure TypeScript (entities, port interfaces)
application/    ← TanStack Query use-case hooks, AccessTokenStore
infrastructure/ ← axios adapters implementing domain ports
presentation/   ← pages, layouts, router, shadcn/ui components
```

### Roles

| Role | Accessible pages |
|------|-----------------|
| Admin | Dashboard, Clients, Transactions, User Management, Activity Logs |
| Analyst | Dashboard, Clients, Transactions |
| Auditor | Dashboard, Transactions |

---

## Local Development

### Prerequisites

| Tool | Version | Install |
|------|---------|---------|
| .NET SDK | 8.0.x | https://dotnet.microsoft.com/download/dotnet/8.0 |
| Node.js | 22.x | https://nodejs.org |
| PostgreSQL | 15+ | https://www.postgresql.org/download/ or via Docker |
| dotnet-ef | 8.x | `dotnet tool install -g dotnet-ef` |

> **Tip:** Run PostgreSQL via Docker to avoid a local install:
> ```bash
> docker run -d --name bankdash-db \
>   -e POSTGRES_DB=bankdash \
>   -e POSTGRES_USER=bankdash_user \
>   -e POSTGRES_PASSWORD=changeme \
>   -p 5432:5432 \
>   postgres:16-alpine
> ```

---

### 1. Backend

#### Configure

`backend/src/BankDash.API/appsettings.json` is the defaults file. For local overrides, create (or edit) `appsettings.Development.json` in the same folder — it is git-ignored:

```json
{
  "ConnectionStrings": {
    "Default": "Host=localhost;Port=5432;Database=bankdash;Username=bankdash_user;Password=changeme"
  },
  "Jwt": {
    "SecretKey": "local_dev_secret_key_at_least_32_characters_long",
    "Issuer": "bankdash-api",
    "Audience": "bankdash-frontend"
  },
  "Seed": {
    "AdminEmail": "admin@bankdash.local",
    "AdminPassword": "Admin@123!"
  },
  "Cors": {
    "AllowedOrigins": ["http://localhost:5173"]
  }
}
```

#### Run migrations

```bash
cd backend

# Set DOTNET_ROOT if dotnet is installed to home dir (Linux/macOS)
export DOTNET_ROOT="$HOME/.dotnet"
export PATH="$PATH:$HOME/.dotnet:$HOME/.dotnet/tools"

dotnet restore
dotnet ef database update \
  --project src/BankDash.Infrastructure \
  --startup-project src/BankDash.API
```

#### Start API

```bash
cd backend
dotnet run --project src/BankDash.API
```

API starts at **http://localhost:5000**.  
Swagger UI: **http://localhost:5000/swagger**

On first run, `IdentitySeeder` seeds the Admin account from `appsettings.Development.json → Seed`.

---

### 2. Frontend

#### Install dependencies

```bash
cd frontend
npm install
```

#### Start dev server

```bash
npm run dev
```

Frontend starts at **http://localhost:5173**.

Vite proxies `/api/*` → `http://localhost:5000` automatically (see `vite.config.ts`), so no CORS configuration is needed during development.

#### Default credentials (seeded by backend)

| Email | Password | Role |
|-------|----------|------|
| admin@bankdash.local | Admin@123! | Admin |

---

### 3. Running both at once (recommended)

Open two terminals:

```bash
# Terminal 1 — API
cd backend && dotnet run --project src/BankDash.API

# Terminal 2 — Frontend
cd frontend && npm run dev
```

Then open **http://localhost:5173**.

---

### Tests

#### Backend unit tests

```bash
cd backend
dotnet test tests/BankDash.UnitTests
```

#### Frontend type check

```bash
cd frontend
npx tsc --noEmit
```

#### Cypress E2E (requires running full stack)

```bash
# Interactive mode (opens Cypress UI)
cd frontend && npx cypress open

# Headless mode
cd frontend && npx cypress run
```

---

## Docker (full stack)

### Prerequisites

- Docker 20+
- Docker Compose v2+ (`docker compose` — note: no hyphen)

### Start

```bash
# 1. Copy env file and fill in secrets
cp .env.example .env

# 2. Build and start all services
docker compose up --build
```

Services started in dependency order:

```
db  →  migrate  →  api  →  frontend
```

| Service | URL |
|---------|-----|
| Frontend (nginx) | http://localhost:80 |
| API | http://localhost:5000 |
| Swagger | http://localhost:5000/swagger |
| PostgreSQL | localhost:5432 |

### Environment variables (`.env`)

| Variable | Description | Default |
|----------|-------------|---------|
| `DB_PASSWORD` | PostgreSQL password | `bankdash_dev` |
| `JWT_KEY` | JWT signing key (min 32 chars) | *(see .env.example)* |
| `SEED_ADMIN_EMAIL` | Seeded admin email | `admin@bankdash.com` |
| `SEED_ADMIN_PASSWORD` | Seeded admin password | `Admin@123!` |

### Stop and remove volumes

```bash
docker compose down -v
```

### Rebuild a single service

```bash
docker compose up --build api
```

### View logs

```bash
docker compose logs -f api
docker compose logs -f frontend
```

---

## Deployment

### Environment variables required in production

Set these as secrets in your hosting environment (never commit them):

```env
DB_PASSWORD=<strong-random-password>
JWT_KEY=<random-string-min-32-chars>
SEED_ADMIN_EMAIL=admin@yourdomain.com
SEED_ADMIN_PASSWORD=<strong-password>
```

Generate a JWT key:
```bash
openssl rand -base64 48
```

### Production docker-compose (no override)

```bash
docker compose -f docker-compose.yml up -d --build
```

The `docker-compose.override.yml` file is only for local dev (hot-reload volumes). It is **not** loaded when specifying `-f docker-compose.yml` explicitly.

### Healthchecks

Docker Compose uses healthchecks to sequence startup:

- `db` → `pg_isready` every 5 s, 10 retries
- `api` → `wget http://localhost:5000/health` every 10 s, 5 retries
- `frontend` starts only after `api` is healthy

### Adding a `/health` endpoint

The `api` healthcheck expects `GET /health` → 200. Add to `Program.cs` if not present:

```csharp
app.MapHealthChecks("/health");
// Also add: builder.Services.AddHealthChecks();
```

### HTTPS in production

Two options:

**Option A — Reverse proxy (recommended)**  
Place nginx or Caddy in front of the `frontend` container. Terminate TLS at the proxy. Set `Cors.AllowedOrigins` to your production domain.

**Option B — ASP.NET Core Kestrel HTTPS**  
Mount a PFX cert and set `ASPNETCORE_Kestrel__Certificates__Default__Path` and `ASPNETCORE_Kestrel__Certificates__Default__Password` env vars.

### Database backups

```bash
# Dump
docker exec bankdash-db pg_dump -U bankdash bankdash > backup.sql

# Restore
docker exec -i bankdash-db psql -U bankdash bankdash < backup.sql
```

---

## CI/CD (GitHub Actions)

| Workflow | Trigger | What it does |
|----------|---------|--------------|
| `backend-ci.yml` | Push/PR on `main`/`develop`, path `backend/**` | restore → build → unit tests |
| `frontend-ci.yml` | Push/PR on `main`/`develop`, path `frontend/**` | npm ci → lint → tsc → build |
| `e2e.yml` | Push to `main` only | docker compose up → Cypress → compose down |

### Required GitHub secrets

Go to **Settings → Secrets and variables → Actions** and add:

| Secret | Required by | Description |
|--------|-------------|-------------|
| `DB_PASSWORD` | `e2e.yml` | PostgreSQL password for the CI stack |
| `JWT_KEY` | `e2e.yml` | JWT signing key (min 32 chars) |
| `SEED_ADMIN_EMAIL` | `e2e.yml` | Admin account email seeded on first run |
| `SEED_ADMIN_PASSWORD` | `e2e.yml` | Admin account password seeded on first run |

All four secrets are **required** — `e2e.yml` will fail if any are missing. `backend-ci.yml` and `frontend-ci.yml` do not need secrets.

---

## Key Design Decisions

- **Token security**: access token stored in JS heap (`AccessTokenStore.ts`), never `localStorage`. Refresh token in HttpOnly SameSite=Strict cookie.
- **RBAC dual layer**: backend `[Authorize(Roles)]` is authoritative. Frontend `ProtectedRoute` is UX-only.
- **EF Core 8 `ComplexProperty`**: used for the `Money` value object (struct) instead of `OwnsOne`.
- **Rate limiting**: ASP.NET Core built-in fixed-window limiter on `/api/auth/login` — 5 req/min per IP.
- **CSV export**: backend streams `CsvHelper` output. Frontend creates a Blob + anchor download.
- **Migrations at startup**: the `migrate` Docker service runs `dotnet ef database update` before the API starts, ensuring schema is always current.
