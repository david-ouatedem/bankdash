# Stage 1: build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY BankDash.sln .
COPY src/BankDash.Domain/BankDash.Domain.csproj src/BankDash.Domain/
COPY src/BankDash.Application/BankDash.Application.csproj src/BankDash.Application/
COPY src/BankDash.Infrastructure/BankDash.Infrastructure.csproj src/BankDash.Infrastructure/
COPY src/BankDash.API/BankDash.API.csproj src/BankDash.API/
COPY tests/BankDash.UnitTests/BankDash.UnitTests.csproj tests/BankDash.UnitTests/

RUN dotnet restore

COPY . .
RUN dotnet publish src/BankDash.API/BankDash.API.csproj -c Release -o /app/publish --no-restore

# Stage 2: migrate — pre-builds into bin/ so dotnet-ef --no-build works at runtime
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS migrate
WORKDIR /src
COPY --from=build /src .
RUN dotnet tool install --global dotnet-ef && \
    dotnet build src/BankDash.API/BankDash.API.csproj -c Release --no-restore
ENV PATH="$PATH:/root/.dotnet/tools"
ENTRYPOINT ["dotnet-ef", "database", "update", \
    "--project", "src/BankDash.Infrastructure", \
    "--startup-project", "src/BankDash.API", \
    "--no-build"]

# Stage 3: runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
EXPOSE 5000
ENV ASPNETCORE_URLS=http://+:5000
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "BankDash.API.dll"]
