# BankDash

Internal banking dashboard SaaS — full-stack portfolio project demonstrating Clean Architecture, JWT/RBAC, and modern DevOps practices.

## Stack

| Layer | Technology |
|-------|-----------|
| Frontend | React 18 + Vite + TypeScript + Tailwind CSS v4 + shadcn/ui |
| Backend | ASP.NET Core 8 + MediatR (CQRS) + EF Core 8 + PostgreSQL |
| Auth | JWT (15 min access token in memory) + HttpOnly refresh cookie (7 days) |
| Tests | xUnit + NSubstitute + FluentAssertions + Cypress |
| Containers | Docker multi-stage + Docker Compose |
| CI | GitHub Actions (backend-ci, frontend-ci, e2e) |

## Architecture

### Backend — 4-layer Clean Architecture (compile-time dependency enforcement)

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

## Roles

| Role | Permissions |
|------|-------------|
| Admin | Full access — user management, activity logs, all pages |
| Analyst | Dashboard, clients, transactions |
| Auditor | Dashboard, transactions (read-only) |

## Quick Start

### Prerequisites
- Docker 20+ and Docker Compose v2+

### Run the full stack

```bash
cp .env.example .env
docker compose up --build
```

| Service | URL |
|---------|-----|
| Frontend | http://localhost:80 |
| API | http://localhost:5000 |
| Swagger | http://localhost:5000/swagger |

Default admin credentials (from `.env`):
- Email: `admin@bankdash.com`
- Password: `Admin@123!`

### Local development (without Docker)

**Backend:**
```bash
cd backend
dotnet restore
dotnet ef database update --project src/BankDash.Infrastructure --startup-project src/BankDash.API
dotnet run --project src/BankDash.API
```

**Frontend:**
```bash
cd frontend
npm install
npm run dev
```

## Running Tests

```bash
# Backend unit tests
cd backend && dotnet test

# Frontend type check + build
cd frontend && npx tsc --noEmit && npm run build

# Cypress E2E (requires running stack)
cd frontend && npx cypress run
```

## Key Design Decisions

- **Token security**: access token stored in JS heap (`AccessTokenStore.ts`), never `localStorage`. Refresh token in HttpOnly SameSite=Strict cookie.
- **RBAC dual layer**: backend `[Authorize(Roles)]` is authoritative. Frontend `ProtectedRoute` is UX-only (hides nav items, redirects wrong-role users).
- **EF Core 8 `ComplexProperty`**: used instead of `OwnsOne` for the `Money` value object (struct — native EF8 feature).
- **Rate limiting**: ASP.NET Core built-in fixed-window limiter on `/api/auth/login` — 5 requests/min per IP.
- **CSV export**: backend streams `CsvHelper` output directly. Frontend creates a Blob + anchor download.

## CI Workflows

| Workflow | Trigger | Steps |
|----------|---------|-------|
| `backend-ci.yml` | Push/PR to main/develop, `backend/**` | restore → build → unit tests |
| `frontend-ci.yml` | Push/PR to main/develop, `frontend/**` | npm ci → lint → tsc → build |
| `e2e.yml` | Push to main | docker compose up → Cypress → compose down |
