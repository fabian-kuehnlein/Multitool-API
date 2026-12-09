# AGENTS.md

.NET 10 / ASP.NET Core REST API (Clean Architecture) for the Multitool app. PostgreSQL via EF Core, Mapster mappings, iCal.NET (`.ics` export in `CalendarService`), xUnit tests. Backend of a separate Angular frontend.

## Auto-loaded rules

The files in `.github/instructions/` are injected into every session and **must always be considered and applied** (the Microsoft .NET/C# conventions are the baseline; the instructions files define the project-specific deviations and take precedence):

- `01-general.instructions.md` — rule hierarchy, project context, general review principles.
- `02-backend.instructions.md` — authoritative for all backend code: no `try/catch` in controllers, exceptions only in services, `ProducesResponseType`, slim controllers.
- `03-testing.instructions.md` — authoritative for all unit tests: naming, AAA, separator comments, expected tests per layer.

Follow them; don't duplicate them here.

## Architecture

4 layers, dependency direction is one-way: `Api → Application → Domain` and `Infrastructure → Application, Domain`.

- `src/Multitool.Api` — entry point (`Program.cs`), controllers, `GlobalExceptionHandler`, cron jobs.
- `src/Multitool.Application` — services (`Services/`), service interfaces (`Interfaces/`), DTOs (`Models/`), Mapster config (`Mappings/MappingConfig.cs`). Registered via `Setup.AddApplication()`.
- `src/Multitool.Domain` — entities, enums, `Domain/Exceptions/`, and **all repository interfaces** (`Interfaces/`). Has an empty `Setup.cs`.
- `src/Multitool.Infrastructure` — EF Core (`Data/AppDbContext.cs`), repository impls (`Repositories/`), auth helpers, external API client. Registered via `Setup.AddInfrastructure(connectionString)`.

Non-obvious quirks:
- DTOs and service interfaces live in `Application`, but repository contracts live in `Domain`. Don't "fix" or relocate this.
- EF mapping config lives entirely in `AppDbContext.OnModelCreating`: snake_case names, schemas `public` (default), `custom`, `worktime`; all `DateTime` columns are `timestamp without time zone` (wall-clock `ValueConverter`).
- Enums are serialized to **camelCase strings** over the wire (`JsonStringEnumConverter(JsonNamingPolicy.CamelCase)` in `Program.cs`).
- Authorization boundaries: `AdminController`/`UserService` are admin-only user management; `AccountController`/`AccountService` handle self-service of the authenticated user (forced credential setup via `PUT api/Account/credentials/setup` while `must_change_password` is set → `SetupAccountCredentialsAsync`, later regular change via `PUT api/Account/credentials` with the current password → `ChangeAccountCredentialsAsync`, plus `POST api/Account/credentials/verify` to confirm the current username/password before a change → `VerifyAccountCredentialsAsync`, which returns `204` and throws `InvalidOperationException` → `400` on mismatch); `AuthenticationController` is login only; `SettingsController` stays preferences only. Keep new self-service account endpoints in `AccountController`, not in `Settings` or `Admin`.

## Commands

Requires .NET SDK 10 (`dotnet --version` should show 10.x).

```powershell
dotnet build ./Multitool.sln -c Release

# Run all tests from the solution root (Docker is required by infrastructure integration tests)
dotnet test

# Individual test projects can still be run separately
dotnet test tests/Multitool.Api.Tests/Multitool.Api.Tests.csproj -c Release --no-build
dotnet test tests/Multitool.Application.Tests/Multitool.Application.Tests.csproj -c Release --no-build
dotnet test tests/Multitool.Infrastructure.Tests/Multitool.Infrastructure.Tests.csproj -c Release --no-build
```

- Infrastructure integration tests use a shared Testcontainers PostgreSQL instance,
  apply EF Core migrations, and reset test data between tests. Docker must be running;
  no local PostgreSQL setup or connection string is required.
- `tests/Multitool.Tests.Shared` is a plain class library (shared test data), not a test project — don't run it as one.
- Focus a single test with `dotnet test <proj> -c Release --no-build --filter <FullyQualifiedName~Name>`.
- CI (`.github/workflows/ci.yml`) restores and builds the solution, then runs the API, Application, and Infrastructure test projects in separate steps. Renovate (not Dependabot) handles NuGet bumps.

## Migrations

- Migrations live in `src/Multitool.Infrastructure/Data/Migrations`; create them with `dotnet ef migrations add <Name>` from the Infrastructure project.
- `AppDbContextFactory.cs` is the design-time factory EF tooling uses. It contains a **hardcoded live Supabase connection string**, so EF tooling may try to reach that database.
- At runtime the connection string comes from `ConnectionStrings:DefaultConnection` / `DB_CONNECTION_STRING` env var (`Setup.AddInfrastructure` throws if missing).
- `Program.cs` auto-applies pending migrations **only in Production** (`app.ApplyMigrations()`).

## Secrets & config

- `src/Multitool.Api/appsettings.Development.json` and `AppDbContextFactory.cs` contain **real committed dev credentials** (Supabase DB, JWT key). Never copy them into docs, logs, tests, or commit new secrets.
- Login is rate-limited (5/min per IP, `login-limit` policy). Registration is admin-only via `AdminController`; there is no public registration endpoint and no `AdminKey` anymore. Administrative routes use `[Authorize(Roles = "Admin")]`.
- Per-user data isolation is enforced through EF Core global query filters in `AppDbContext` (see `IUserEntity`/`IUserContext`). `FindAsync` bypasses query filters — use `FirstOrDefaultAsync` instead.
- Swagger is enabled only in Development (`/swagger`). Background cron jobs (`CleanUpPastEventsCronJob`, `CleanUpPastTodosCronJob`) run every minute in dev config and purge old data.

## Dependency Management

- Renovate is configured to ignore NuGet major version updates.
- Major dependency upgrades (e.g. .NET, EF Core, ASP.NET Core, Npgsql, Swashbuckle, Microsoft.Extensions packages) must be evaluated and performed manually.
- Do not propose or automatically apply major version upgrades as part of routine dependency maintenance.
- Minor and patch updates are handled through Renovate and can be applied normally.
- When reviewing dependencies, assume the current major version is intentional unless explicitly instructed otherwise.