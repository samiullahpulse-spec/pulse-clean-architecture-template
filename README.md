# MyProject — Clean Architecture ASP.NET Core Web API Template

A production-ready starting point for ASP.NET Core Web APIs. It ships with the plumbing every
project needs (persistence, authentication, validation, logging, error handling, paging, health
checks, tests), so a new project starts with business features instead of infrastructure.

| | |
|---|---|
| **Runtime** | .NET 10 (LTS), C# latest |
| **Style** | Clean Architecture, CQRS with MediatR, feature folders |
| **Data** | EF Core 10 + SQL Server, migrations, soft delete, audit columns |
| **Security** | ASP.NET Core Identity (core) + JWT bearer, role policies |
| **Cross-cutting** | FluentValidation pipeline, global exception handling, Serilog, correlation ids |
| **API** | URL versioning, Swagger/OpenAPI, standard response envelope, health checks |
| **Tests** | xUnit, Moq, FluentAssertions, WebApplicationFactory + in-memory SQLite |

## Install the template and create your project

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download). Run these in cmd, PowerShell or any terminal.

**Option A: from NuGet** (the simplest way):

```bash
dotnet new install Pulse.CleanArchitecture.Templates
```

**Option B: from GitHub source:**

```bash
git clone https://github.com/samiullahpulse-spec/pulse-clean-architecture-template.git
dotnet new install ./pulse-clean-architecture-template
```

**Create a project with your own name:**

```bash
dotnet new pulse-api -n YourProjectName --allow-scripts yes
cd YourProjectName
dotnet build
```

On Windows, `dotnet new` then runs `setup-dev.ps1` once. The script:

* picks a free LocalDB database name: `YourProjectNameDb`, or `YourProjectNameDb1`, `YourProjectNameDb2`, …
  if that name already exists;
* stores a random JWT signing key in user-secrets.

So the project runs straight away with **F5** in Visual Studio. Without `--allow-scripts yes`, `dotnet new`
asks before running the script (answer **Y**). If you skipped it, run it yourself in the project folder:
`powershell -ExecutionPolicy Bypass -File setup-dev.ps1`. On macOS/Linux, follow the [Quick start](#1-quick-start).

By default the project is clean: authentication, users and all the reusable building blocks,
with no business entities. Add `--include-sample` to also get the sample **Product** feature
(entity, CRUD endpoints, migration and tests) as a worked example of the CQRS flow:

```bash
dotnet new pulse-api -n YourProjectName --include-sample
```

**Choose API or Web.** `--app-type` picks what you get (in Visual Studio's *New Project* dialog it is the
**Application type** dropdown):

| `--app-type` | You get |
|---|---|
| `api` (default) | The Web API only (Swagger, JWT, CQRS), no UI |
| `web` | The Web API **plus** a Blazor WebAssembly app (`src/YourProjectName.Web`) with sign in, registration, profile, sign out and an admin **Users** page |

```bash
dotnet new pulse-api -n YourProjectName --app-type api --allow-scripts yes
dotnet new pulse-api -n YourProjectName --app-type web --allow-scripts yes
```

**Project access.** `--projects` lists the projects users can be given access to (works with both types;
with `api` you assign them through the endpoints below):

```bash
dotnet new pulse-api -n YourProjectName --app-type web --projects "RodMain,QC,LDA" --allow-scripts yes
```

How project access works:

1. Users register normally (no project).
2. An administrator gives them projects, on the **Users** page (a checkbox per project) or with
   `PUT /api/v1/users/{userId}/projects/{project}` (`DELETE` removes it).
3. At their next sign-in the user's token carries their projects (`project` claims).
4. Protect endpoints per project: `[Authorize(Policy = "Project:QC")]`. Users without that project get
   **403**; administrators pass every project policy. `GET /api/v1/projects/{project}/access` checks access.

Projects are listed in `appsettings.json` → `ProjectAccess:Projects`; add or rename them there. Memberships
are stored as Identity user claims (`AspNetUserClaims`), so no migration is needed.

You need an administrator for the Users page. Seed one with user-secrets before the first run (§1, step 3):
`Seed:AdminEmail` and `Seed:AdminPassword`.

With `--app-type web`, in Visual Studio pick the **API + Web** launch profile (next to the Start button) to run both, then open
<https://localhost:7090>. The frontend reads the API address from `src/YourProjectName.Web/wwwroot/appsettings.json`,
and the API allows the frontend's origin in `Cors:AllowedOrigins` (`appsettings.Development.json`).

Other options: `--company Acme`, `--http-port 5000`, `--https-port 7000`. Then follow the
[Quick start](#1-quick-start) to set the JWT key and run it. See
[§13](#13-creating-a-new-project-from-the-template) for all options.

> The `Product` code referenced throughout this README is that optional sample. Create a project
> with `--include-sample` to read it as a reference while building your own features.

---

## Contents

1. [Quick start](#1-quick-start)
2. [Architecture overview](#2-architecture-overview)
3. [Project responsibilities](#3-project-responsibilities)
4. [NuGet packages](#4-nuget-packages)
5. [Configuration](#5-configuration)
6. [Database and migrations](#6-database-and-migrations)
7. [Authentication and authorization](#7-authentication-and-authorization)
8. [API conventions](#8-api-conventions)
9. [How to add a new entity](#9-how-to-add-a-new-entity)
10. [How to create commands and queries](#10-how-to-create-commands-and-queries)
11. [How to add new services](#11-how-to-add-new-services)
12. [Testing](#12-testing)
13. [Creating a new project from the template](#13-creating-a-new-project-from-the-template)
14. [Architectural decisions](#14-architectural-decisions)
15. [Optional modules and customization](#15-optional-modules-and-customization)

---

## 1. Quick start

**Prerequisites:** .NET SDK 10.0.100+, SQL Server or LocalDB (Windows: installed with Visual Studio).

> **Windows + LocalDB:** if `setup-dev.ps1` ran when the project was created (see
> [Install](#install-the-template-and-create-your-project)), steps 1–2 are already done. Just press F5.

```bash
# 1. Restore local tools (dotnet-ef) and packages
dotnet tool restore
dotnet restore

# 2. Set the JWT signing key (>= 32 chars). Stored outside the repo by user-secrets.
dotnet user-secrets set "Jwt:SecretKey" "<a-long-random-string-at-least-32-characters>" --project src/MyProject.WebAPI

# 3. (Optional) seed an administrator account at startup
dotnet user-secrets set "Seed:AdminEmail" "admin@example.com" --project src/MyProject.WebAPI
dotnet user-secrets set "Seed:AdminPassword" "<a-strong-password>" --project src/MyProject.WebAPI

# 4. Run (Development applies migrations automatically and enables Swagger)
dotnet run --project src/MyProject.WebAPI --launch-profile http
```

Open <http://localhost:5080/swagger>. Generate a key in PowerShell with
`[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))`
or in bash with `openssl rand -base64 48`.

The Development connection string targets `(localdb)\MSSQLLocalDB`. For another server, override it:
`dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<connection string>" --project src/MyProject.WebAPI`.

Try it:

```bash
curl -X POST http://localhost:5080/api/v1/auth/register -H "Content-Type: application/json" \
     -d '{"email":"jane@example.com","password":"Str0ng!Passw0rd","fullName":"Jane"}'
curl -X POST http://localhost:5080/api/v1/auth/login -H "Content-Type: application/json" \
     -d '{"email":"jane@example.com","password":"Str0ng!Passw0rd"}'
# use data.accessToken from the response:
curl http://localhost:5080/api/v1/auth/me -H "Authorization: Bearer <token>"
# with the sample feature (--include-sample):
curl -X POST http://localhost:5080/api/v1/products -H "Authorization: Bearer <token>" \
     -H "Content-Type: application/json" -d '{"name":"Desk","sku":"DSK-1","price":199.99,"stockQuantity":5}'
curl "http://localhost:5080/api/v1/products?pageNumber=1&pageSize=10&sortBy=price&sortDescending=true"
```

---

## 2. Architecture overview

```
                    ┌──────────────────────────────┐
                    │        MyProject.WebAPI      │  HTTP, controllers, middleware,
                    │  (composition root/Program)  │  Swagger, versioning, auth policies
                    └───────┬──────────────┬───────┘
                            │              │ (DI registration only)
                            ▼              ▼
┌──────────────────────────────┐   ┌──────────────────────────────┐
│    MyProject.Application     │◄──│   MyProject.Infrastructure   │
│ CQRS handlers, validators,   │   │ EF Core, SQL Server, Identity,│
│ behaviors, DTOs, interfaces  │   │ JWT, repositories, services  │
└───────────────┬──────────────┘   └──────────────────────────────┘
                │
                ▼
┌──────────────────────────────┐
│      MyProject.Domain        │  Entities, value rules, domain events,
│     (no dependencies)        │  repository / unit-of-work contracts
└──────────────────────────────┘
```

**Dependency rule:** arrows point inward. Domain depends on nothing; Application depends only on
Domain; Infrastructure implements Application/Domain interfaces; WebAPI wires everything together.
Controllers only talk to MediatR (`ISender`) — never to `DbContext` or Infrastructure types.

**Request flow** (e.g. `POST /api/v1/products`):

```
HTTP ─► CorrelationIdMiddleware ─► Serilog request logging ─► ExceptionHandlingMiddleware
     ─► Authentication/Authorization ─► ProductsController ─► ISender.Send(CreateProductCommand)
     ─► LoggingBehavior ─► ValidationBehavior ─► TransactionBehavior (if ITransactionalRequest)
     ─► CreateProductCommandHandler ─► IRepository<Product> / IUnitOfWork
     ─► SaveChanges interceptors: dispatch domain events, set audit columns, soft delete
```

**CQRS split:**

* **Commands** (writes) load/persist aggregates through `IRepository<T>` and commit with `IUnitOfWork`.
  Easy to unit test with mocks.
* **Queries** (reads) project straight from `IApplicationDbContext` with `AsNoTracking()` and
  `Select(...)`, so SQL fetches only the needed columns. No repository bloat with query methods.

---

## 3. Project responsibilities

| Project | Contains | Must NOT contain |
|---|---|---|
| `MyProject.Domain` | `BaseEntity`, `AuditableEntity`, `ISoftDelete`, `IDomainEvent`, `DomainException`, entities (`Product`), enums, events, `IRepository<T>`, `IUnitOfWork` | Any NuGet/framework dependency, persistence attributes, DTOs |
| `MyProject.Application` | Feature folders (commands, queries, handlers, validators), pipeline behaviors, exceptions, `ApiResponse`, `PagedQuery`/`PagedResult`, DTOs, explicit mappings, abstractions (`ICurrentUserService`, `IIdentityService`, `ITokenService`, `IApplicationDbContext`) | SQL Server, HTTP, Identity types |
| `MyProject.Infrastructure` | `ApplicationDbContext`, entity configurations, migrations, interceptors, generic repository, unit of work, Identity + JWT, current-user service, health check, DB initializer/seeder | Business rules, controllers |
| `MyProject.WebAPI` | `Program.cs`, controllers, middleware, Swagger, versioning, authorization policies, CORS, health endpoints, `appsettings*.json` | Business logic, direct database access |
| `MyProject.UnitTests` | Domain, handler, validator and behavior tests (no I/O) | Database or HTTP |
| `MyProject.IntegrationTests` | API tests via `WebApplicationFactory`, repository and query tests on SQLite | — |

Folder map:

```
src/MyProject.Application/Features/Products/
├── Commands/
│   ├── CreateProduct/   CreateProductCommand, …Validator, …Handler
│   ├── UpdateProduct/
│   └── DeleteProduct/
├── Queries/
│   ├── GetProductById/
│   ├── GetProducts/     paged + filtered + sorted (ProductSortFields whitelist)
│   └── GetAllProducts/
└── EventHandlers/       ProductCreatedEventHandler
```

---

## 4. NuGet packages

All versions are pinned once in [`Directory.Packages.props`](Directory.Packages.props) (Central Package
Management). Project files reference packages without versions.

| Package | Version | Layer | Purpose |
|---|---|---|---|
| MediatR | 12.5.0 | Application | Request/handler dispatch, pipeline behaviors, notifications |
| FluentValidation (+ DependencyInjectionExtensions) | 12.1.1 | Application | Input validation, auto-registered validators |
| Microsoft.EntityFrameworkCore | 10.0.15 | Application | `DbSet`/async LINQ for query handlers (provider-agnostic) |
| Microsoft.EntityFrameworkCore.SqlServer | 10.0.15 | Infrastructure | SQL Server provider, retry strategy |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 10.0.15 | Infrastructure | User/role store, password hashing, lockout |
| Microsoft.AspNetCore.Authentication.JwtBearer | 10.0.15 | Infrastructure | JWT validation (+ token creation via `JsonWebTokenHandler`) |
| Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore | 10.0.15 | Infrastructure | Database readiness check |
| Microsoft.EntityFrameworkCore.Tools | 10.0.15 | WebAPI (dev only) | `dotnet ef` / Package Manager Console design-time support |
| Serilog.AspNetCore | 10.0.0 | WebAPI | Structured logging, request logging, config-driven setup |
| Serilog.Sinks.Console / Serilog.Sinks.File | 6.1.1 / 7.0.0 | WebAPI | Console and rolling JSON file sinks |
| Swashbuckle.AspNetCore | 10.3.1 | WebAPI | OpenAPI document + Swagger UI with JWT "Authorize" |
| Asp.Versioning.Mvc.ApiExplorer | 10.2.1 | WebAPI | URL-segment API versioning, one Swagger doc per version |
| xunit / xunit.runner.visualstudio / Microsoft.NET.Test.Sdk | 2.9.3 / 3.1.5 / 17.14.1 | Tests | Test framework and runner |
| Moq | 4.20.72 | Tests | Mocks for handler tests |
| FluentAssertions | 7.2.0 | Tests | Readable assertions |
| Microsoft.AspNetCore.Mvc.Testing | 10.0.15 | Tests | `WebApplicationFactory` in-memory API host |
| Microsoft.EntityFrameworkCore.Sqlite | 10.0.15 | Tests | Real relational test database in memory |
| coverlet.collector | 6.0.4 | Tests | Code coverage (`dotnet test --collect:"XPlat Code Coverage"`) |

> **Licensing note.** MediatR ≥ 13, AutoMapper ≥ 15 and FluentAssertions ≥ 8 moved to commercial
> licences. This template pins the last Apache-2.0 releases of MediatR and FluentAssertions and uses
> explicit mapping instead of AutoMapper. If your organization holds licences, upgrading is a
> one-line change in `Directory.Packages.props` (MediatR 13+ also needs `cfg.LicenseKey = ...`).

To upgrade everything: edit `Directory.Packages.props` (`MicrosoftExtensionsVersion` covers all
`Microsoft.*` 10.0.x packages), then `dotnet build` and `dotnet test`.

---

## 5. Configuration

Configuration uses the Options pattern with validation at startup (`ValidateDataAnnotations` +
`ValidateOnStart`): a missing/invalid value stops the app immediately with a clear message.

| Section | Options class | Notes |
|---|---|---|
| `ConnectionStrings:DefaultConnection` | — | Name configurable via `Database:ConnectionStringName` |
| `Database` | `DatabaseOptions` | `MaxRetryCount`, `CommandTimeoutSeconds`, `EnableSensitiveDataLogging`, `EnableDetailedErrors`, `InitializationStrategy` (`None` / `Migrate` / `EnsureCreated`), `SeedOnStartup` |
| `Jwt` | `JwtOptions` | `Issuer`, `Audience`, `SecretKey` (≥ 32 chars, **secret**), `AccessTokenLifetimeMinutes` |
| `Seed` | `SeedOptions` | `AdminEmail`, `AdminPassword` (**secret**, optional) |
| `Swagger` | `SwaggerSettings` | `Enabled`, `Title` |
| `Cors` | `CorsSettings` | `AllowedOrigins` (empty = no cross-origin access) |
| `Serilog` | Serilog | Levels, sinks (`WriteTo:Console`, `WriteTo:File`), enrichers |

Environment files:

* `appsettings.json` — safe defaults, **no secrets**, Swagger off, no automatic migrations.
* `appsettings.Development.json` — LocalDB, `Migrate` on startup, Swagger on, debug logging, local CORS origins.
* `appsettings.Production.json` — no auto-migration, Swagger off, JSON console logs (for log shippers).

**Secrets never go in appsettings files.** Use:

* Development: `dotnet user-secrets` (the WebAPI project has a `UserSecretsId`).
* Production: environment variables (double underscore for nesting) or a secret store
  (Azure Key Vault, AWS Secrets Manager, Kubernetes secrets):

```bash
ConnectionStrings__DefaultConnection="Server=...;Database=...;User Id=...;Password=..."
Jwt__SecretKey="..."
ASPNETCORE_ENVIRONMENT=Production
```

Serilog sinks are configured as named objects (`WriteTo:Console`, `WriteTo:File`), so any environment
can override one sink's arguments without repeating the others.

---

## 6. Database and migrations

The EF Core CLI is a local tool (`.config/dotnet-tools.json`); run `dotnet tool restore` once.

```bash
# Add a migration (after changing entities/configurations)
dotnet ef migrations add <Name> --project src/MyProject.Infrastructure --startup-project src/MyProject.WebAPI --output-dir Persistence/Migrations

# Apply migrations to the configured database
dotnet ef database update --project src/MyProject.Infrastructure --startup-project src/MyProject.WebAPI

# Remove the last (unapplied) migration
dotnet ef migrations remove --project src/MyProject.Infrastructure --startup-project src/MyProject.WebAPI

# Check that the model and the last migration are in sync (useful in CI)
dotnet ef migrations has-pending-model-changes --project src/MyProject.Infrastructure --startup-project src/MyProject.WebAPI

# Generate an idempotent SQL script for production deployments
dotnet ef migrations script --idempotent --project src/MyProject.Infrastructure --startup-project src/MyProject.WebAPI -o artifacts/migrate.sql

# Or build a self-contained migration bundle executable
dotnet ef migrations bundle --project src/MyProject.Infrastructure --startup-project src/MyProject.WebAPI -o artifacts/efbundle.exe
```

**Startup behavior** (`Database:InitializationStrategy`): `Migrate` in Development, `None` in
Production (apply the script/bundle from your pipeline), `EnsureCreated` in tests. Roles (and the
optional admin) are seeded when `SeedOnStartup` is `true`.

Built-in persistence conventions:

* **Audit columns** — `AuditableEntityInterceptor` fills `CreatedAt/By` on insert and `ModifiedAt/By` on
  update (from `ICurrentUserService` and `TimeProvider`). Updates can never overwrite `Created*`.
* **Soft delete** — entities implementing `ISoftDelete` are converted from DELETE to UPDATE and hidden
  by a named global query filter. See deleted rows with
  `context.Products.IgnoreQueryFilters()`; the SKU unique index is filtered on `IsDeleted = 0`.
* **UTC everywhere** — all `DateTime` values are stored and returned as UTC.
* **Domain events** — raised by entities, published through MediatR just before `SaveChanges`, inside
  the same unit of work.
* **Resilience** — SQL Server retry-on-failure; `IUnitOfWork.ExecuteInTransactionAsync` runs user
  transactions through the execution strategy.

---

## 7. Authentication and authorization

* **Users** — ASP.NET Core Identity *core* (user/role stores, PBKDF2 hashing, lockout after 5 failures
  for 15 min) without cookie authentication. `ApplicationUser` adds `FullName`; add columns there.
* **Tokens** — `POST /api/v1/auth/login` returns an HS256 JWT with `sub`, `email`, `name`, `jti` and one
  `role` claim per role. Inbound claim mapping is disabled, so claim names stay as issued.
* **Registration** — `POST /api/v1/auth/register` creates the user in the `User` role (transactional:
  user + role assignment commit together).
* **Roles** — `Administrator`, `User` (`Application/Common/Security/Roles.cs`), seeded at startup.
* **Policies** — `AuthorizationPolicies.AdministratorOnly` (used on `DELETE /products/{id}`).
  Add policies in `WebAPI/Extensions/ServiceCollectionExtensions.cs` (`AddAuthorizationBuilder()`).
* **Current user** — inject `ICurrentUserService` (`UserId`, `UserName`, `IsAuthenticated`, `IsInRole`).
* **Consistent errors** — `ApiAuthorizationResultHandler` returns the standard envelope for 401/403.

Configure per environment:

```json
"Jwt": { "Issuer": "MyProject", "Audience": "MyProject.Clients", "AccessTokenLifetimeMinutes": 60 }
```

**Extending or replacing:**

* *Refresh tokens:* add a `RefreshToken` entity + `RefreshTokenCommand`; keep `ITokenService` for access tokens.
* *External identity provider (Entra ID, Auth0, Keycloak, Duende):* replace the `AddJwtBearer` options
  in `Infrastructure/DependencyInjection.cs` with `options.Authority = ...; options.Audience = ...;`,
  remove the Auth feature/controller and `IdentityService`, and keep `ICurrentUserService` (adjust the
  claim type if your provider doesn't use `sub`).
* *Asymmetric signing (RS256):* swap the `SymmetricSecurityKey` for an `RsaSecurityKey` in both
  `JwtTokenService` and the bearer options.

---

## 8. API conventions

**Envelope.** Every body uses `ApiResponse` / `ApiResponse<T>`:

```json
{ "success": true, "message": "Product created.", "data": { ... }, "errors": null, "traceId": null }
{ "success": false, "message": "One or more validation errors occurred.",
  "errors": { "Name": ["'Name' must not be empty."] }, "traceId": "00-4bf9…-01" }
```

**Error mapping** (`ExceptionHandlingMiddleware`):

| Exception | Status |
|---|---|
| `ValidationException` (FluentValidation, model binding) | 400 + `errors` |
| `UnauthorizedException`, missing/invalid token | 401 |
| `ForbiddenAccessException`, failed policy | 403 |
| `NotFoundException` | 404 |
| `ConflictException` | 409 |
| `DomainException` (invariant violated) | 422 |
| anything else | 500 (details only in Development) |

**Paging, filtering, sorting.** List queries derive from `PagedQuery`:
`?pageNumber=1&pageSize=10&searchTerm=desk&sortBy=price&sortDescending=true` (+ feature filters such as
`status=Active`). `pageSize` ≤ 100. `sortBy` is validated against a per-query whitelist, so user input
never reaches dynamic LINQ or reflection. Results are `PagedResult<T>` with `totalCount`, `totalPages`,
`hasNextPage`, `hasPreviousPage`.

**Versioning.** URL segment: `/api/v1/...`. Add `[ApiVersion("2.0")]` to a new controller (or action
with `[MapToApiVersion]`); Swagger gets a `v2` document automatically. Responses carry
`api-supported-versions`.

**Observability.** `X-Correlation-ID` is accepted or generated, echoed back and attached to all log
events. One summary log line per request (method, path, status, elapsed, user id). Request bodies are
never logged.

**Health.** `GET /health/live` (process up, no dependencies — use for liveness probes) and
`GET /health/ready` (checks tagged `ready`, e.g. the database — use for readiness probes).

---

## 9. How to add a new entity

Example: `Customer`.

1. **Domain** — `src/MyProject.Domain/Entities/Customer.cs`:

   ```csharp
   public sealed class Customer : AuditableEntity, ISoftDelete   // ISoftDelete is optional
   {
       private Customer() { }                                     // EF Core
       public string Name { get; private set; } = string.Empty;
       public string Email { get; private set; } = string.Empty;
       public bool IsDeleted { get; private set; }
       public DateTime? DeletedAt { get; private set; }
       public string? DeletedBy { get; private set; }

       public static Customer Create(string name, string email)
       {
           if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Name is required.");
           return new Customer { Name = name.Trim(), Email = email.Trim().ToLowerInvariant() };
       }
       public void MarkAsDeleted(DateTime at, string? by) { IsDeleted = true; DeletedAt = at; DeletedBy = by; }
       public void Restore() { IsDeleted = false; DeletedAt = null; DeletedBy = null; }
   }
   ```

2. **Configuration** — `src/MyProject.Infrastructure/Persistence/Configurations/CustomerConfiguration.cs`:

   ```csharp
   public sealed class CustomerConfiguration : AuditableEntityConfiguration<Customer>
   {
       public override void Configure(EntityTypeBuilder<Customer> builder)
       {
           base.Configure(builder);                     // key, audit + soft-delete columns
           builder.ToTable("Customers");
           builder.Property(c => c.Name).HasMaxLength(200).IsRequired();
           builder.Property(c => c.Email).HasMaxLength(256).IsRequired();
           builder.HasIndex(c => c.Email).IsUnique().HasFilter("[IsDeleted] = 0");
       }
   }
   ```

   Configurations, the soft-delete filter, audit columns, `IRepository<Customer>` and
   `IUnitOfWork` are all picked up automatically — no registration needed.

3. **Read access** — add to `IApplicationDbContext` and `ApplicationDbContext`:

   ```csharp
   DbSet<Customer> Customers { get; }                        // interface
   public DbSet<Customer> Customers => Set<Customer>();      // ApplicationDbContext
   ```

4. **Migration** — `dotnet ef migrations add AddCustomers --project src/MyProject.Infrastructure --startup-project src/MyProject.WebAPI --output-dir Persistence/Migrations`

5. **DTO + mapping** — `Application/DTOs/Customers/CustomerDto.cs` and
   `Application/Mappings/CustomerMappings.cs` (a `Projection` expression for queries and a `ToDto()`
   extension for commands, like `ProductMappings`).

6. **Features + controller** — see the next section.

---

## 10. How to create commands and queries

Create one folder per use case under `Application/Features/<Feature>/Commands|Queries/<UseCase>/`.

**Command** (write):

```csharp
// Features/Customers/Commands/CreateCustomer/CreateCustomerCommand.cs
public sealed record CreateCustomerCommand(string Name, string Email) : IRequest<CustomerDto>;

// …/CreateCustomerCommandValidator.cs — runs automatically before the handler
public sealed class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
{
    public CreateCustomerCommandValidator()
    {
        RuleFor(c => c.Name).NotEmpty().MaximumLength(200);
        RuleFor(c => c.Email).NotEmpty().EmailAddress();
    }
}

// …/CreateCustomerCommandHandler.cs
public sealed class CreateCustomerCommandHandler(IRepository<Customer> repository, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCustomerCommand, CustomerDto>
{
    public async Task<CustomerDto> Handle(CreateCustomerCommand request, CancellationToken ct)
    {
        if (await repository.ExistsAsync(c => c.Email == request.Email, ct))
            throw new ConflictException("Email already in use.");

        var customer = Customer.Create(request.Name, request.Email);
        await repository.AddAsync(customer, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return customer.ToDto();
    }
}
```

Use `IRequest` (no result) for commands like delete. Add `ITransactionalRequest` to a command only if its
handler calls `SaveChanges` more than once and the saves must commit together.

**Paged query** (read):

```csharp
public sealed record GetCustomersQuery : PagedQuery, IRequest<PagedResult<CustomerDto>>;

public sealed class GetCustomersQueryValidator : PagedQueryValidator<GetCustomersQuery>
{
    public GetCustomersQueryValidator() : base(["name", "email", "createdAt"]) { }
}

public sealed class GetCustomersQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetCustomersQuery, PagedResult<CustomerDto>>
{
    private static readonly Dictionary<string, Expression<Func<Customer, object>>> Sort =
        new(StringComparer.OrdinalIgnoreCase) { ["name"] = c => c.Name, ["email"] = c => c.Email, ["createdAt"] = c => c.CreatedAt };

    public Task<PagedResult<CustomerDto>> Handle(GetCustomersQuery request, CancellationToken ct) =>
        context.Customers.AsNoTracking()
            .Where(c => request.SearchTerm == null || c.Name.Contains(request.SearchTerm))
            .ApplySorting(request.SortBy, request.SortDescending, Sort, c => c.CreatedAt)
            .ThenBy(c => c.Id)
            .Select(CustomerMappings.Projection)
            .ToPagedResultAsync(request.PageNumber, request.PageSize, ct);
}
```

**Controller** — thin: bind, send, wrap.

```csharp
[ApiVersion("1.0")]
[Authorize]
public sealed class CustomersController(ISender sender) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<CustomerDto>>>> Get([FromQuery] GetCustomersQuery query, CancellationToken ct)
        => Ok(ApiResponse<PagedResult<CustomerDto>>.Ok(await sender.Send(query, ct)));

    [HttpPost]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> Create(CreateCustomerCommand command, CancellationToken ct)
    {
        var dto = await sender.Send(command, ct);
        return CreatedAtAction(nameof(Get), new { version = Request.RouteValues["version"] }, ApiResponse<CustomerDto>.Ok(dto));
    }
}
```

**Domain events** — raise in the entity (`AddDomainEvent(new CustomerCreatedEvent(Id))`) and handle with
`INotificationHandler<DomainEventNotification<CustomerCreatedEvent>>` in `Features/<Feature>/EventHandlers`.

**New pipeline behavior** (e.g. caching, authorization) — implement `IPipelineBehavior<TRequest,TResponse>`
in `Application/Common/Behaviors` and add `cfg.AddOpenBehavior(typeof(MyBehavior<,>))` in
`Application/DependencyInjection.cs` (order = registration order).

---

## 11. How to add new services

1. Define the abstraction where it is *consumed*: `Application/Common/Interfaces/IEmailSender.cs`.
2. Implement it in Infrastructure: `Infrastructure/Services/SmtpEmailSender.cs`.
3. If it needs settings, add an options class with data annotations and bind it with validation:

   ```csharp
   services.AddOptions<SmtpOptions>()
       .Bind(configuration.GetSection(SmtpOptions.SectionName))
       .ValidateDataAnnotations()
       .ValidateOnStart();
   services.AddScoped<IEmailSender, SmtpEmailSender>();
   ```

   in `Infrastructure/DependencyInjection.cs` (put secrets in user-secrets / environment variables).
4. For an external dependency, add a health check tagged `ready`:
   `services.AddHealthChecks().AddCheck<SmtpHealthCheck>("smtp", tags: ["ready"]);`
5. Inject the interface into handlers; mock it in unit tests.

Lifetimes: `Scoped` for anything touching `DbContext` or the current user, `Singleton` for stateless
thread-safe services, `HttpClient`-based services via `services.AddHttpClient<IFoo, Foo>()`.

---

## 12. Testing

```bash
dotnet test                                     # all tests
dotnet test tests/MyProject.UnitTests           # fast, no I/O
dotnet test --collect:"XPlat Code Coverage"     # coverage (Cobertura XML in TestResults/)
```

* **Unit tests** — domain rules (`ProductTests`), handlers with Moq (`CreateProductCommandHandlerTests`),
  validators with `FluentValidation.TestHelper`, pipeline behaviors.
* **Integration tests** — `CustomWebApplicationFactory` boots the real API in memory with:
  * a private shared-cache **in-memory SQLite** database (real SQL, constraints, filters, transactions),
    schema created with `EnsureCreated`, interceptors kept;
  * a **test JWT key** set through configuration (test-only value);
  * a **policy scheme** that authenticates requests with `X-Test-UserId` / `X-Test-Roles` headers through
    `TestAuthHandler`, and everything else through the real JWT handler (see
    `factory.CreateUserClient()`, `CreateAdminClient()`, `CreateClientAs(id, roles)`).
* **Persistence tests** — `SqliteTestDatabase` gives a context with the production model and
  interceptors plus a controllable clock and current user (`RepositoryTests`, `GetProductsQueryHandlerTests`).

SQLite cannot `ORDER BY` or compare `decimal` columns; tests avoid that, or use SQL Server for those
cases (e.g. Testcontainers).

---

## 13. Creating a new project from the template

The repository root is a `dotnet new` template (`.template.config/template.json`), published on
nuget.org as **`Pulse.CleanArchitecture.Templates`** with the short name **`pulse-api`**.

**Install from nuget.org** (any machine, any command prompt):

```bash
dotnet new install Pulse.CleanArchitecture.Templates
dotnet new pulse-api -n Acme.Orders
```

**Install from GitHub source:**

```bash
git clone https://github.com/samiullahpulse-spec/pulse-clean-architecture-template.git
dotnet new install ./pulse-clean-architecture-template
```

**Install from a local checkout** (to try template changes before publishing):

```bash
templatepack\install-local.cmd          # packs to ./nupkg and installs it
```

**Publish a new version** (bump `<Version>` in `templatepack/Pulse.CleanArchitecture.Templates.csproj` first):

```bash
templatepack\publish.cmd <NUGET_API_KEY>
```

**Create a project:**

```bash
dotnet new pulse-api -n Acme.Orders --company Acme --http-port 5100 --https-port 7100 -o Acme.Orders
cd Acme.Orders
dotnet tool restore
dotnet build
dotnet test
```

| Parameter | Default | Effect |
|---|---|---|
| `-n, --name` | folder name | Replaces `MyProject` everywhere: solution/project/folder/file names, namespaces, DB name, log file name, Swagger title, JWT issuer. Characters not allowed in C# names (such as `-`) become `_` (`My-App` gives `My_App`) |
| `--company` | `MyCompany` | Assembly `Company` metadata |
| `--http-port` / `--https-port` | `5080` / `7080` | Launch profile ports |
| `--include-sample` | `false` | Adds the sample `Product` feature: entity, commands/queries, controller, `Products` table in the initial migration, and its unit/integration tests |
| `--app-type` | `api` | `api`: Web API only. `web`: also adds `src/<Name>.Web`, a Blazor WebAssembly app (sign in, register, profile, admin Users page) and an **API + Web** Visual Studio launch profile |
| `--projects` | (none) | Comma-separated projects, e.g. `"RodMain,QC,LDA"`. Admins assign users to them; endpoints require them with `[Authorize(Policy = "Project:QC")]`. Stored in `ProjectAccess:Projects` |
| `--allow-scripts yes` | prompt | Runs `setup-dev.ps1` (Windows): free LocalDB name + JWT key in user-secrets |

A fresh `UserSecretsId` is generated for each project. Manage templates with
`dotnet new list pulse`, `dotnet new uninstall Pulse.CleanArchitecture.Templates`
(or the folder path when installed from source). Bump `<Version>` in `templatepack/*.csproj` when publishing changes.

After creating a project, set secrets (§1) and add your first entity (§9). If you used
`--include-sample`, remove the sample `Product` feature when you no longer need it (see §15).

---

## 14. Architectural decisions

| Decision | Why |
|---|---|
| **Domain has zero dependencies**; `IDomainEvent` is a plain marker wrapped in `DomainEventNotification<T>` | Domain stays portable and testable; MediatR is an Application concern. |
| **Commands use `IRepository<T>` + `IUnitOfWork`; queries use `IApplicationDbContext`** | Writes get a small, mockable, aggregate-oriented API; reads keep EF's full projection power without a repository full of query methods. The generic repository is registered once as an open generic, so it costs nothing per entity. |
| **Application references `Microsoft.EntityFrameworkCore` (not SQL Server)** | Pragmatic: `IQueryable` + async operators in query handlers. The provider stays in Infrastructure. |
| **Unit of Work kept thin** | `DbContext` already is one. `IUnitOfWork` exists to (a) commit from handlers without exposing `DbContext`, and (b) run multi-save operations in a transaction that is safe with the retry strategy. |
| **`TransactionBehavior` is opt-in** (`ITransactionalRequest`) | A single `SaveChanges` is already atomic; wrapping every request would add cost for nothing. |
| **No AutoMapper** — explicit `Projection` expressions + `ToDto()` | Compile-time safety, no runtime config/reflection, translates to SQL, and avoids AutoMapper's commercial licence (v15+). Mapster is a drop-in if you prefer a library. |
| **MediatR 12.5.0 / FluentAssertions 7.2.0 pinned** | Last Apache-2.0 versions. Upgrade if licensed. |
| **Identity *core* + self-issued JWT** | Real user store and password security without cookie auth. `IIdentityService`/`ITokenService` isolate it, so swapping to an external IdP touches only Infrastructure. |
| **Options pattern, lazy reads, `ValidateOnStart`** | Fail fast on bad config; tests and environments can override anything. |
| **Interceptors for audit/soft delete/events** | Cross-cutting persistence rules live in one place; handlers can't forget them. |
| **Guid v7 keys set in the domain** | Ids are known before saving (events, links), time-ordered for index locality. |
| **UTC `DateTime` + `TimeProvider`** | No time-zone ambiguity; time is injectable and testable. |
| **Exception-based error flow mapped by one middleware** | Handlers stay linear; the API's error contract is defined in one place. |
| **`SuppressImplicitRequiredAttributeForNonNullableReferenceTypes`** | FluentValidation is the single source of validation messages. |
| **EF Tools in the WebAPI (startup) project, `PrivateAssets=all`** | `dotnet ef`/PMC require design-time assets in the startup project; they never flow to consumers or production output. |
| **SQLite for integration tests** | Real relational behavior with zero setup and fast CI. Use Testcontainers + SQL Server when you need provider-specific behavior. |
| **`TreatWarningsAsErrors` + NuGet audit as warnings** | Keeps code clean while a newly published advisory doesn't break unrelated builds (it still shows as a warning). |

---

## 15. Optional modules and customization

| To… | Do this |
|---|---|
| Remove the **sample Product feature** (only present with `--include-sample`) | Delete `Domain/Entities/Product.cs`, `Domain/Enums/ProductStatus.cs`, `Domain/Events/ProductCreatedEvent.cs`, `Application/Features/Products`, `Application/DTOs/Products`, `Application/Mappings/ProductMappings.cs`, `Infrastructure/.../ProductConfiguration.cs`, `ProductsController`, the `Products` `DbSet` and product tests; delete `Persistence/Migrations` and add a fresh `InitialCreate`. |
| Remove **authentication** | Delete `Features/Auth`, `AuthController`, `Infrastructure/Identity`, change `ApplicationDbContext` to derive from `DbContext`, remove `AddIdentityAndJwt` and the `[Authorize]` attributes, keep `ICurrentUserService` returning null. |
| Remove **API versioning** | Remove `AddApiVersioningWithExplorer`, `[ApiVersion]` attributes and the `v{version:apiVersion}` route segment; register a single `SwaggerDoc("v1", …)`. |
| Use **another database** | Swap `Microsoft.EntityFrameworkCore.SqlServer` for the provider package (e.g. `Npgsql.EntityFrameworkCore.PostgreSQL`), change `UseSqlServer` in `Infrastructure/DependencyInjection.cs`, replace the `[IsDeleted] = 0` index filters with the provider's syntax, and regenerate migrations. |
| Disable **soft delete** for an entity | Don't implement `ISoftDelete` on it. |
| Add **caching / rate limiting / output caching / OpenTelemetry** | Register in `AddWebApi` / `UseWebApi` (ASP.NET Core has built-ins for all of these). |
| Change **response shape** | Edit `ApiResponse` and the three places that create error bodies (`ExceptionHandlingMiddleware`, `ApiAuthorizationResultHandler`, `InvalidModelStateResponseFactory`). |
