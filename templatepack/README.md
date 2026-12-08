# Pulse Clean Architecture Web API template

A `dotnet new` template for a production-ready ASP.NET Core (.NET 10) Web API built on Clean Architecture.

## Install

Requires the .NET 10 SDK. Run in cmd, PowerShell or any terminal:

```
dotnet new install Pulse.CleanArchitecture.Templates
```

Or install from the GitHub source:

```
git clone https://github.com/samiullahpulse-spec/pulse-clean-architecture-template.git
dotnet new install ./pulse-clean-architecture-template
```

## Create a project

```
dotnet new pulse-api -n Acme.Orders
cd Acme.Orders
dotnet tool restore
dotnet build
dotnet test
```

`-n` sets your project name. It is applied everywhere: project and folder names, namespaces, database name, log file name, Swagger title and JWT issuer.

| Option | Default | Description |
|---|---|---|
| `-n, --name` | current folder name | Project/namespace name, e.g. `Acme.Orders`. Characters not allowed in C# names (such as `-`) become `_`, so `My-App` gives `My_App` |
| `--company` | `MyCompany` | Assembly `Company` metadata |
| `--http-port` | `5080` | HTTP port of the launch profile |
| `--https-port` | `7080` | HTTPS port of the launch profile |
| `--include-sample` | `false` | Adds a sample Product CRUD feature (with migration and tests) as a worked example |
| `--app-type` | `api` | `api`: Web API only. `web`: the API plus a Blazor WebAssembly frontend (sign in, register, profile, admin Users page) |
| `--projects` | (none) | Projects users can be given access to, e.g. `"RodMain,QC,LDA"`. An admin assigns users; endpoints use `[Authorize(Policy = "Project:QC")]` |

Projects are clean by default: authentication, users and the reusable building blocks, with no business entities.

**Windows:** add `--allow-scripts yes`, or answer **Y** when asked, and a one-time setup script runs. It
picks a free LocalDB database name (`Acme.OrdersDb`, or `Acme.OrdersDb1`, `Acme.OrdersDb2`, … if the
name already exists) and stores a random JWT key in user-secrets. Then open the solution and press F5:

```
dotnet new pulse-api -n Acme.Orders --allow-scripts yes
```

**macOS/Linux** (or if you skipped the script): set a JWT signing key and run:

```
dotnet user-secrets set "Jwt:SecretKey" "<at least 32 random characters>" --project src/Acme.Orders.WebAPI
dotnet run --project src/Acme.Orders.WebAPI --launch-profile http
```

Open http://localhost:5080/swagger. The generated `README.md` documents the architecture and how to extend it.

## What you get

- **Layers:** Domain, Application, Infrastructure and WebAPI, plus unit and integration test projects.
- **CQRS:** MediatR with logging, validation (FluentValidation) and transaction pipeline behaviors.
- **Data:** EF Core 10 with SQL Server, migrations, generic repository and unit of work, audit columns, soft delete and domain events.
- **Security:** ASP.NET Core Identity with JWT bearer tokens, role-based policies and admin seeding.
- **Cross-cutting:** Serilog structured logging, correlation IDs and global exception handling with a standard response envelope.
- **API:** Swagger/OpenAPI, URL API versioning, pagination/filtering/sorting and health checks (`/health/live`, `/health/ready`).
- **Tests:** xUnit, Moq, FluentAssertions and WebApplicationFactory with in-memory SQLite.
- **Build:** Central Package Management, `.editorconfig` and strongly typed options validated at startup.

## Update / uninstall

```
dotnet new install Pulse.CleanArchitecture.Templates   # installs the latest version
dotnet new uninstall Pulse.CleanArchitecture.Templates
```
