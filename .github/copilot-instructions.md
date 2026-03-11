# Copilot Instructions

Version 0.1

## Project

Refer to [Project Instructions](instructions/project.instructions.md).

### Tech Stack

Unless specified in the [Project Instructions](instructions/project.instructions.md), assume the following tech stack.

#### Backend (.NET)
- **.NET 10**
- **C# 14.0** (LangVersion 14.0)
- **Entity Framework Core 10** for data access with SQL Server
- **SQL Server Always Encrypted** for sensitive data
- **Neo Framework** (Singular's proprietary framework for model apps, identity, authorization, notifications, reporting)
- **ASP.NET Core** Web APIs
- **OpenIddict** for OAuth2/OIDC authentication
- **Serilog** for structured logging
- **Azure Key Vault** for secret management
- **IronPdf** for PDF generation
- **EPPlus** for Excel operations
- **SignalR** for real-time notifications
- **Quartz** for job scheduling
- **xUnit.v3** for unit testing

#### Frontend (React)
- **React 19** with TypeScript 5.9
- **Neo React Framework** (@singularsystems/neo-*) for UI components and patterns
- **Axios** for HTTP requests
- **MobX** for state management
- **Inversify** for dependency injection
- **Yarn 4** (with Plug'n'Play enabled)
- **CRACO** for build configuration
- **SASS** for styling with **Bootstrap 5.3**
- **Highcharts** for data visualization
- **TSLint** for code linting

#### Infrastructure
- **Docker** with BuildKit
- **Kubernetes/Helm** for deployment
- **Azure** cloud platform (AKS, Key Vault, Storage, etc.)
- **GoCD** for CI/CD pipelines
- **Terraform** for infrastructure provisioning
- **GitHub** for source control

### Project Structure

#### Backend

##### Naming Conventions

- Controllers follow pattern: `{Domain}QueryController`, `{Domain}CommandController`
- Services follow pattern: `{Domain}QueryService`, `{Domain}CommandService`
- DbContexts: `{Module}DbContext`

##### Service Patterns

- **CQRS-lite**: Separate Query/Command controllers and services
- **Query Services** - Read-only operations returning data
- **Command Services** - Write operations that modify state

##### Entity Framework

- Migrations go in `*.Models.Migrations` projects

##### Code Analysis

- Configured in applicable `.editorconfig`
- Projects enforce `EnforceCodeStyleInBuild`, `RunAnalyzersDuringBuild`, `EnableNETAnalyzers`
- XML documentation is required (`GenerateDocumentationFile`)

##### Configuration

- Use layered appsettings: `appsettings.json`, `appsettings.{Environment}.json`
- Deployment uses `appsettings.template.psd1` with GoCD environment variable substitution
- Options Pattern: Configuration bound to strongly-typed options classes
- Configuration should be validated during startup and an `ConfigurationErrorsException` should be raised if invalid

##### Multi-Tenancy

- When enabled, all data is tenant-scoped via `TenantId` field
- DbContexts implement `IMultiTenancyDbContext`
- `ITenantService` provides current tenant context
- Use `TenantService.RunWithOverrideTenantIdAsync()` to manually set the tenant context when the tenant context is not available through normal identification. This often happens during background work, or scheduled jobs.

##### Unit Testing

- Use [xUnit.v3](https://www.nuget.org/packages/xunit.v3) as the test framework
- Prefer mocked interface implementations for mocking. Do not use [Moq](https://www.nuget.org/packages/Moq).
- Use in-memory database contexts using [Microsoft.EntityFrameworkCore.InMemory](https://www.nuget.org/packages/Microsoft.EntityFrameworkCore.InMemory)
- Public, protected and internal methods should be unit tested

##### Known Patterns & Notes

- **Central Package Management**: All NuGet versions defined in applicable `Directory.Packages.props`
- **Blueprint Configuration**: `blueprint.json` defines all projects, build pipelines, and deployment targets
- **Service Communication**: APIs communicate via HTTP clients (contracts defined in `*.Contracts` projects)
- **Background Jobs**: Use Neo.Jobs with Quartz for scheduled tasks
- **Audit Trail**: Automatically handled by `AuditTrailProcessor` on SaveChanges. Entities must implement `IAuditTrailValueObjectEntity` for simple audit trails, or, if targeting SQL Server, `IAuditTrailEntity` and `ITemporalEntity` for full audit trails using SQL Temporal tables, or, if not targeting SQL Server, decorate the model class with the `AuditInclude` attribute.

##### General

- Avoid the use of [MediatR](https://www.nuget.org/packages/MediatR).
- Avoid the use of the Repository Pattern.

#### Frontend

##### Architecture

- Pattern: MVVM
- Views in `Views/` folder with `.tsx` extension
- ViewModels in same folder with `VM.ts` suffix
- Use `@NeoModel` decorator on ViewModels
- Extend `Views.ViewModelBase` for ViewModels
- Extend `Views.ViewBase<TViewModel>` for Views

##### Dependency Injection

- Use `AppService.get(Types.X.Y)` to resolve dependencies
- Register services in `DomainModule.ts`
- Define service identifiers in `DomainTypes.ts`

##### State Management

- Use MobX observables
- Use `@observer` decorator on React components
- Use Neo's `List<T>` for collections

## Backend Standards

Refer to [Backend Instructions](instructions/backend.instructions.md).

## Frontend Standards

Refer to [Frontend Instructions](instructions/frontend.instructions.md).

## SQL Instructions

Refer to [SQL Instructions](instructions/sql.instructions.md).

## Neo Framework

Refer to [Neo Instructions](instructions/neo.instructions.md).

## Authentication

Refer to [Identity Instructions](instructions/identity.instructions.md).