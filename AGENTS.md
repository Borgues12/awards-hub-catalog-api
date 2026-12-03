# AGENTS.md

## Scope
- Repository: `ah-p1-catalogo` / `AwardsHub.Catalog` (.NET, `net11.0`).
- Read first: `docs/P1-catalogo.md` (P1 plan and hard rules) and `docs/VISION.md` (shared Awards Hub conventions).
- Current state is an early skeleton; `AwardsHub.Catalog.Api/Program.cs` still contains the default weatherforecast template.

## Commands
- SDK/build check: `dotnet --list-sdks` then `dotnet build AwardsHub.Catalog.slnx`.
- All tests: `dotnet test AwardsHub.Catalog.slnx`.
- Single project: `dotnet test AwardsHub.Catalog.ArchitectureTests/AwardsHub.Catalog.ArchitectureTests.csproj` or `AwardsHub.Catalog.IntegrationTests/AwardsHub.Catalog.IntegrationTests.csproj`.
- Single test: `dotnet test <test-project.csproj> --filter "FullyQualifiedName~TestName"`.
- Run API: `dotnet run --project AwardsHub.Catalog.Api/AwardsHub.Catalog.Api.csproj`.
- Planned P1 seed command (when implemented): `dotnet run --project AwardsHub.Catalog.Api -- --seed`.

## Solution boundaries
- `AwardsHub.Catalog` - domain, persistence, features, queries. Must not reference ASP.NET Core.
- `AwardsHub.Catalog.Contracts` - public read DTOs. Must not reference ASP.NET Core and must not depend on `AwardsHub.Catalog`.
- `AwardsHub.Catalog.Api` - thin host / Minimal APIs; wires endpoints.
- `AwardsHub.Catalog.ArchitectureTests` / `AwardsHub.Catalog.IntegrationTests` - xUnit tests.
- Intended refs per `docs/P1-catalogo.md`: `Api -> Catalog, Contracts`; `Catalog -> Contracts`; `ArchitectureTests -> Catalog`; `IntegrationTests -> Catalog, Api`. Verify `.csproj` references before relying on them.

## P1 implementation rules (from `docs/P1-catalogo.md`)
- Follow P1 **one step at a time**; after each step run its verification, report output, and wait for confirmation before continuing.
- PostgreSQL is the source of truth; schema is `catalog`. No joins to other schemas.
- EF Core is for writes/migrations only; Dapper is for reads only and only over `catalog`. Dapper usage belongs in `Features/` query classes.
- Minimal APIs; each vertical slice registers its own endpoints. Expected feature layout: `Domain/`, `Persistence/`, `Features/<Area>/<UseCase>/`.
- Entity/column names in English; DB tables/columns in `snake_case`. EF migrations history stays in `catalog`.
- Seed is manual/idempotent (`--seed`), not run on API startup. Migrations are applied manually with `dotnet ef database update`.
- Do not invent seed data; mark uncertain data as example and call it out.
- Local dev credentials belong only in `appsettings.Development.json`/`docker-compose`; no real credentials.
- NuGet packages: explicit stable versions; report if any package does not support `net11.0`.
- Out of scope for P1: API writes/auth, external ingestion, messaging, cache, full-text search, Redis/Wolverine/Temporal/pgvector/LLM.

## Docs / sources of truth
- `docs/P1-catalogo.md` - P1 scope, model, endpoints, step-by-step plan, decisions.
- `docs/VISION.md` - cross-prototype Awards Hub vision and shared conventions.
- If docs conflict with executable config/scripts, trust the executable source and keep AGENTS.md verifiable.
