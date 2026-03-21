# Coding Standards

This document defines the coding standards and conventions used across the EtfSA project. All contributors must follow these standards to ensure consistency, readability, and maintainability.

---

## Table of Contents

1. [Project Architecture](#1-project-architecture)
2. [Solution Structure](#2-solution-structure)
3. [Backend Standards (C# / .NET)](#3-backend-standards-c--net)
4. [Frontend Standards (React / TypeScript)](#4-frontend-standards-react--typescript)
5. [API Design Standards](#5-api-design-standards)
6. [Security & Authorization](#6-security--authorization)
7. [Error Handling](#7-error-handling)
8. [Testing Standards](#8-testing-standards)
9. [Styling Standards](#9-styling-standards)
10. [Configuration & Environment](#10-configuration--environment)

---

## 1. Project Architecture

### Technology Stack

| Layer | Technology |
|-------|-----------|
| Frontend | React 19, TypeScript 5.6, MobX, SCSS |
| Backend | .NET 8.0, C# 12, Entity Framework Core |
| Authentication | IdentityServer4 / OpenIddict |
| Framework | Neo (Singular Systems enterprise framework) |
| Package Managers | Yarn 4.9 (client), NuGet (server) |
| Containerization | Docker (Linux) |
| Cloud | Azure |
| CI/CD | GoCD |

### Architectural Patterns

- **Backend:** Domain-Driven Design (DDD) with bounded contexts and CQRS (Command Query Responsibility Segregation)
- **Frontend:** Class-based components with MobX observable state and ViewModel pattern
- **Data Access:** Entity Framework Core via DbContext (implicit repository pattern)
- **Dependency Injection:** Built-in .NET DI (server), Inversify (client)

---

## 2. Solution Structure

### Backend Structure (Layered + Domain-Based)

Each bounded context follows a consistent layered architecture:

```
Server/EtfSA.Domain/
├── EtfSA.[BoundedContext].Api/          # Controllers, route configuration
│   └── Controllers/[Feature]/           # Feature-grouped controllers
├── EtfSA.[BoundedContext].App/          # Application services
│   └── Services/[Feature]/              # Feature-grouped services
├── EtfSA.[BoundedContext].Contracts/    # Interfaces and abstractions
├── EtfSA.[BoundedContext].Models/       # Domain models, DbContext, queries
│   └── Models/[Feature]/               # Feature-grouped models
│       └── Queries/                     # Lookup DTOs and criteria classes
├── EtfSA.[BoundedContext].Models.Migrations/  # EF Core migrations
└── EtfSA.[BoundedContext].Tests/        # Unit and integration tests
```

**Bounded Contexts:** Core, Finance, Resourcing, Integrations, IdentityServer

### Frontend Structure (Feature-Based Vertical Slicing)

Each feature module contains its own complete vertical slice:

```
Client/EtfSA.WebApp/src/
├── App/                    # Core application shell
│   ├── Components/         # Shared/reusable UI components
│   ├── Models/             # App-level models
│   ├── Services/           # App-level services
│   ├── Views/              # App-level pages/screens
│   └── Styles/             # Global styles and variables
├── Domain/                 # Domain feature module
│   ├── ApiClients/         # HTTP API client classes
│   ├── Components/         # Domain-specific components
│   ├── Models/             # Domain model classes
│   ├── Services/           # Domain services
│   ├── Views/              # Domain pages and sub-views
│   └── Styles/             # Domain-specific styles
├── Identity/               # Identity/Auth module
├── Integrations/           # Integrations module
├── Reporting/              # Reporting module
└── Resourcing/             # Resourcing module
```

---

## 3. Backend Standards (C# / .NET)

### 3.1 Naming Conventions

| Element | Convention | Example |
|---------|-----------|---------|
| Classes | PascalCase | `CatalogueCommandService` |
| Interfaces | PascalCase with `I` prefix | `ICatalogueCommandService` |
| Methods | PascalCase | `SaveAccountAsync` |
| Async Methods | PascalCase with `Async` suffix | `GetAccountAsync` |
| Properties | PascalCase | `AccountId`, `ModifiedOn` |
| Private Fields | camelCase | `modelDbContext`, `authorisationService` |
| Local Variables | camelCase | `existingAccount`, `pageRequest` |
| Constants | PascalCase | `MainConnectionStringKey` |
| Enums | PascalCase (name and values) | `TrackingState.Modified` |
| Namespaces | PascalCase, dot-separated | `EtfSA.Core.Models.Catalogues` |

### 3.2 File Naming

| File Type | Pattern | Example |
|-----------|---------|---------|
| Entity | `[EntityName].cs` | `Account.cs` |
| Service Interface | `I[Feature][Command\|Query]Service.cs` | `ICatalogueCommandService.cs` |
| Service Implementation | `[Feature][Command\|Query]Service.cs` | `CatalogueCommandService.cs` |
| Controller | `[Feature][Command\|Query]Controller.cs` | `CatalogueCommandController.cs` |
| Lookup DTO | `[EntityName]Lookup.cs` | `AccountLookup.cs` |
| Criteria | `[EntityName]Criteria.cs` | `AccountCriteria.cs` |
| Roles | `[Feature]Roles.cs` | `CatalogueRoles.cs` |

### 3.3 Controller Standards

- Controllers inherit from `ControllerBase`
- Decorated with `[Route("api/[feature]")]` and `[ApiController]`
- Split into **Command** and **Query** controllers (CQRS)
- Use primary constructors (C# 12) with explicit field assignment
- All action methods return `Task<T>`
- Authorization via `[RequireRole(...)]` on each action

```csharp
[Route("api/catalogue")]
[ApiController]
public class CatalogueCommandController(
    ICatalogueCommandService catalogueCommandService
) : ControllerBase
{
    private readonly ICatalogueCommandService catalogueCommandService = catalogueCommandService;

    [HttpPost("account")]
    [RequireRole(CatalogueRoles.Accounts.Edit)]
    public Task<AccountLookup?> SaveAccount([FromBody] Account account)
    {
        return this.catalogueCommandService.SaveAccountAsync(account);
    }
}
```

**Controller Method Naming:**

| Operation | HTTP Method | Method Name Pattern |
|-----------|-------------|-------------------|
| Get single | `[HttpGet]` | `Get[Entity]` |
| Get paged list | `[HttpPost]` | `Get[Entity]LookupsPaged` |
| Get lookup list | `[HttpPost]` | `Get[Entity]Lookups` |
| Save (create/update) | `[HttpPost]` | `Save[Entity]` |
| Delete | `[HttpDelete]` | `Delete[Entity]` |

**Parameter Binding:**
- `[FromBody]` for request bodies (POST/PUT)
- `[FromRoute]` for URL path parameters
- `[FromQuery]` for query string parameters

### 3.4 Service Standards

- Implement a corresponding interface (`I[Service]`)
- Registered as `Scoped` in DI container
- Split into **Command** and **Query** services
- Use primary constructors with `ModelDbContext` and other dependencies
- All async methods use `.ConfigureAwait(false)` on every `await`
- Async method names end with `Async`

```csharp
public class CatalogueCommandService(
    ModelDbContext modelDbContext,
    IAuthorisationService authorisationService
) : ICatalogueCommandService
{
    private readonly ModelDbContext modelDbContext = modelDbContext;
    private readonly IAuthorisationService authorisationService = authorisationService;

    public async Task<AccountLookup?> SaveAccountAsync(Account account)
    {
        if (account.TrackingState == TrackingState.Deleted)
        {
            await this.DeleteAccountAsync(account.AccountId).ConfigureAwait(false);
            return null;
        }

        return await this.InsertOrUpdateAccountAsync(account).ConfigureAwait(false);
    }
}
```

**Query Service Patterns:**
- Return `IQueryable<T>` for composable queries
- Use criteria objects with `MatchesCriteria()` for filtering
- Use `.ToPageAsync()` extension for pagination
- Project to Lookup DTOs via `.Select()`

### 3.5 Entity/Model Standards

- Inherit from `ModelBase<T>`
- Implement feature interfaces: `ITemporalEntity`, `IAuditTrailEntity`, `ISoftDeleteEntity`
- Primary key named `[EntityName]Id` (integer), decorated with `[Key]`
- Use `required` keyword (C# 11) for mandatory string properties
- Validation attributes: `[Required]`, `[MaxLength(n)]`
- Audit and navigation properties decorated with `[JsonIgnore]`
- DateTime columns use `[Column(TypeName = "datetime2")]`
- Business rules defined via `AddBusinessRules()` override
- Unique constraints via `[Index(nameof(Property), IsUnique = true)]` at class level

```csharp
[Index(nameof(Code), IsUnique = true)]
[Index(nameof(Name), IsUnique = true)]
public class Account : ModelBase<Account>, ITemporalEntity, IAuditTrailEntity, ISoftDeleteEntity
{
    [Key]
    public int AccountId { get; set; }

    [Required]
    [MaxLength(10)]
    public required string Code { get; set; }

    [Required]
    [MaxLength(50)]
    public required string Name { get; set; }

    [JsonIgnore]
    public int ModifiedBy { get; set; }

    [JsonIgnore]
    [Column(TypeName = "datetime2")]
    public DateTime ModifiedOn { get; set; }

    [JsonIgnore]
    [ForeignKey(nameof(ModifiedBy))]
    public User? ModifiedByUser { get; set; }

    // ... audit and soft delete properties
}
```

### 3.6 Lookup DTO Standards

- Named `[EntityName]Lookup`
- Located in `Models/[Feature]/Queries/` directory
- Include a parameterless constructor and a constructor from the entity
- Use `[Display(Name = "...")]` attributes for UI labels
- Only include properties needed for display
- Audit fields use formatted display strings (e.g., `CreatedDisplay`, `ModifiedDisplay`)

### 3.7 Criteria Standards

- Named `[EntityName]Criteria`
- Located in `Models/[Feature]/Queries/` directory
- Filter properties are nullable (`string?`, `int?`)
- Expose `MatchesCriteria()` returning `Expression<Func<T, bool>>`
- Support case-insensitive text matching via `.ToLower().Contains()`
- Null-safe filtering (null criteria value means "no filter")

```csharp
public class CompanyCriteria
{
    public string? FilterText { get; set; }
    public int? CompanyId { get; set; }

    public Expression<Func<Company, bool>> MatchesCriteria()
    {
        return company =>
            (this.CompanyId == null || company.CompanyId == this.CompanyId)
            && (string.IsNullOrWhiteSpace(this.FilterText)
                || company.Name.ToLower().Contains(this.FilterText.Trim().ToLower()));
    }
}
```

### 3.8 Data Access Patterns

| Operation | Pattern |
|-----------|---------|
| Get by ID | `.FindAsync(id)` with null-coalescing throw |
| Get with filter | `.Where(criteria.MatchesCriteria())` |
| Get with relations | `.Include(x => x.Navigation)` |
| Paged results | `.ToPageAsync(pageRequest)` |
| Read-only queries | `.AsNoTracking()` |
| Insert/Update | `.ApplyChanges(entity)` → `.SaveChangesAsync()` → `.AcceptChanges(entity)` |
| Delete | `.Remove(entity)` → `.SaveChangesAsync()` |
| Project to DTO | `.Select(x => new Lookup { ... })` |

### 3.9 Import Ordering (C#)

Imports are ordered in groups, alphabetically within each group:

1. `System.*` namespaces
2. `Microsoft.*` namespaces
3. Third-party / framework namespaces (`Neo.*`, `Serilog.*`, etc.)
4. Application namespaces (`EtfSA.*`)

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Neo.Model;
using Neo.Model.AuditTrail;
using EtfSA.Core.Identity;
```

### 3.10 Modern C# Features in Use

| Feature | Version | Usage |
|---------|---------|-------|
| Primary constructors | C# 12 | Controllers and services |
| `required` properties | C# 11 | Entity mandatory fields |
| Nullable reference types | C# 8+ | Enabled project-wide |
| Expression trees | - | Criteria `MatchesCriteria()` methods |
| Pattern matching | C# 9+ | `switch` expressions on `TrackingState` |

### 3.11 Unit Tests

Use xUnit.v3 as the test framework
Prefer mocked interface implementations for mocking. Do not use Moq.
Use in-memory database contexts using Microsoft.EntityFrameworkCore.InMemory
Public, protected and internal methods should be unit tested

---

## 4. Frontend Standards (React / TypeScript)

### 4.1 General Conventions

- **Component style:** Class-based components (not functional/hooks)
- **State management:** MobX with `@observable` decorators and `makeObservable()`
- **Reactivity:** `@observer` decorator from `mobx-react` on all components
- **Base classes:** Components extend `Views.ViewBase`, ViewModels extend `Views.ViewModelBase`
- **Dependency injection:** Inversify via `AppService.get(Types.X.Y)`
- **Strict TypeScript:** `strict`, `noImplicitAny`, `strictNullChecks` enabled

### 4.2 File Naming Conventions

| File Type | Pattern | Example |
|-----------|---------|---------|
| Component | `ComponentName.tsx` | `HeaderPanel.tsx` |
| ViewModel | `ComponentNameVM.ts` | `CityModalVM.ts` |
| Model | `ModelName.ts` | `City.ts`, `Account.ts` |
| API Client | `[Feature][Query\|Command]ApiClient.ts` | `CatalogueQueryApiClient.ts` |
| Routes | `[Module]Routes.ts` | `DomainRoutes.ts` |
| Types/DI | `[Module]Types.ts` | `DomainTypes.ts` |
| Styles | `ComponentName.scss` | `Sidebar.scss` |

All filenames use **PascalCase**.

### 4.3 Component Structure

Components follow a consistent internal ordering:

1. `@observer` decorator
2. Class declaration with props interface
3. Private service/dependency injections
4. Constructor (with `bind` for event handlers)
5. Public observable properties
6. Public callback properties
7. Lifecycle methods (`componentDidMount`, `componentDidUpdate`)
8. Private helper methods
9. Public methods
10. `render()` method

```tsx
@observer
class Sidebar extends React.Component<ISidebarProps> {
    private routeService = AppService.get(Types.App.Services.RouteService);
    private appLayout = AppService.get(Types.App.Services.AppLayout);

    constructor(props: ISidebarProps) {
        super(props);
        this.onExpanderClick = this.onExpanderClick.bind(this);
        makeObservable(this);
    }

    private onExpanderClick() { /* ... */ }

    public render() { /* ... */ }
}
```

### 4.4 ViewModel Structure

ViewModels follow a consistent pattern:

1. Class declaration extending `Views.ViewModelBase`
2. Constructor with DI dependencies and `this.makeObservable()`
3. Public observable properties (task runners, models, flags)
4. Public callback properties
5. Public methods (setup, CRUD operations)
6. Private helper methods

```typescript
export default class CityModalVM extends Views.ViewModelBase {
    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        private notifications = AppService.get(Types.Neo.UI.GlobalNotifications),
        private catalogueCommandApi = AppService.get(Types.Domain.ApiClients.CatalogueCommandApi)
    ) {
        super(taskRunner);
        this.makeObservable();
    }

    public city: City | null = null;
    public afterCitySaved: (() => void) | null = null;

    public async saveCity() {
        // ... implementation
    }
}
```

### 4.5 Props Typing

- Props interfaces use `I` prefix and `Props` suffix
- Optional properties use `?` operator
- Callbacks typed with explicit return types

```typescript
interface IStateButtonProps {
    taskRunner?: ITaskRunner;
    bind: IPropertyInstance<boolean | null>;
    states?: StateButtonState[];
    afterStateChanged?: (previousValue: boolean | null) => void;
}
```

### 4.6 Event Handler Naming

- Use `on[EventName]` convention for event handler methods: `onExpanderClick`, `onVehicleSelected`
- Alternative pattern: `[action]Clicked` for simple click handlers: `logoutClicked`
- Event handlers must be bound in the constructor: `this.onExpanderClick = this.onExpanderClick.bind(this)`

### 4.7 API Client Patterns (CQRS)

API clients are split into **Query** and **Command** clients:

- Return `AxiosPromise<T>` types
- Interfaces prefixed with `I`
- Registered in module `Types.ts` file via `ServiceIdentifier`

```typescript
export interface ICatalogueCommandApiClient {
    saveAccount(account: Model.PartialPlainObject<Account>): AxiosPromise<Model.PlainObject<AccountLookup>>;
    saveAccounts(accounts: Array<Model.PartialPlainObject<Account>>): AxiosPromise<Array<Model.PlainTrackedObject<Account>>>;
}
```

### 4.8 Async Operations

- Use `TaskRunner` for managing async operations (loading states, error handling)
- Wrap async calls in `taskRunner.run(async () => { ... })`
- Use `try/catch` with notification service for user feedback
- Use `NotificationDuration.Standard` for notification timeouts

```typescript
public createEntity() {
    this.modalTaskRunner.run(async () => {
        try {
            const response = await this.commandApi.create(this.command!.toJSObject());
            this.notifications.addSuccess("Success", "Entity created successfully", NotificationDuration.Standard);
            if (this.afterCreated) {
                this.afterCreated(response.data);
            }
        } catch (error) {
            this.notifications.addDanger("Error", "Failed to create entity.", NotificationDuration.Standard);
        }
    });
}
```

### 4.9 Model Classes (Frontend)

- Extend `ModelBase` from Neo framework
- Define `static typeName` property
- Use `@Rules` decorators for validation (`@Rules.Required()`, `@Rules.StringLength(n)`)
- Properties use default values

```typescript
export default class City extends ModelBase {
    static typeName = "City";

    public cityId: number = 0;

    @Rules.Required()
    @Rules.StringLength(100)
    public name: string = "";
}
```

### 4.10 Form Handling

- Use `Neo.FormGroup` with `bind` property for form fields
- Use `Neo.Modal` with `bindModel` for modal forms
- Validation via `ValidationDisplayMode.Always` in modal forms
- Disable submit when `taskRunner.isBusy` or `!model.isValid`

```tsx
<Neo.Modal
    bindModel={viewModel.meta.command}
    formProps={{ validationDisplayMode: ValidationDisplayMode.Always }}
    acceptButton={{
        onClick: async () => { await viewModel.save(); },
        disabled: viewModel.modalTaskRunner.isBusy || !viewModel.command?.isValid
    }}>
    {(command: Command) => (
        <>
            <Neo.FormGroup bind={command.meta.name} />
            <Neo.FormGroup bind={command.meta.code} />
        </>
    )}
</Neo.Modal>
```

### 4.11 Import Ordering (TypeScript)

Imports are grouped in the following order:

1. React and core framework imports
2. Neo / third-party library imports
3. Local service and type imports (AppService, Types)
4. Relative imports from domain/models
5. CSS/SCSS imports (last)

```typescript
import React from 'react';
import { Neo } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import { AppService, Types } from '../../DomainTypes';
import CityModalVM from './CityModalVM';
import '../../Styles/Catalogues.scss';
```

### 4.12 Route Configuration

- `MenuRoutes` array for sidebar navigation items
- `PureRoutes` array for non-menu accessible routes
- Routes include `name`, `path`, `icon`, `component`, and optional `role`
- Role-based route access control

```typescript
const MenuRoutes: IAppMenuItem[] = [
    {
        name: "Catalogues", children: [
            {
                name: "General",
                path: "/catalogues",
                icon: "settings",
                component: CatalogueView,
                role: CatalogueRoles.CataloguesScreen.Access
            },
        ]
    },
];
```

### 4.13 Type Registration (Dependency Injection)

- Module-level `Types.ts` files define service identifiers
- Use `AppServices.ServiceIdentifier<T>` for type-safe DI tokens
- Organized by category: `ApiClients`, `Services`

```typescript
const DomainTypes = {
    ApiClients: {
        CatalogueCommandApi: new AppServices.ServiceIdentifier<ICatalogueCommandApiClient>("..."),
        CatalogueQueryApi: new AppServices.ServiceIdentifier<ICatalogueQueryApiClient>("..."),
    },
    Services: {
        DataCache: new AppServices.ServiceIdentifier<DomainDataCache>("..."),
    }
};
```

---

## 5. API Design Standards

### 5.1 Route Conventions

- Base path: `api/[feature-name]`
- Use **kebab-case** for all route segments: `api/system-management`, `api/business-unit-area`
- Hierarchical nesting for sub-resources: `api/bookings/business-unit`

### 5.2 Endpoint Patterns

| Operation | HTTP Method | Route Pattern | Example |
|-----------|-------------|---------------|---------|
| Get single entity | GET | `api/[resource]/{id}` | `GET api/system-management/business-unit-area/123` |
| Get lookup list | POST | `api/[resource]/lookup` | `POST api/catalogue/account/lookup` |
| Get paged list | POST | `api/[resource]/lookup/paged` | `POST api/catalogue/account/lookup/paged` |
| Save (create/update) | POST | `api/[resource]` | `POST api/catalogue/account` |
| Batch save | POST | `api/[resource]s` | `POST api/catalogue/accounts` |
| Delete | DELETE | `api/[resource]/{id}` | `DELETE api/catalogue/account/123` |

### 5.3 Request/Response Conventions

- Paged queries use `PageRequest<TCriteria>` request wrapper
- Paged responses use `PageResult<TLookup>` response wrapper
- Save operations return the saved entity's Lookup DTO (or `null` for deletes)
- Batch operations return `List<T>`

---

## 6. Security & Authorization

### 6.1 Role Definition Structure

- One role class per domain/module, implementing `IRoles`
- Nested enums for each entity/feature area
- Standard operations: `View`, `Create`, `Edit`, `Delete`
- Enum values decorated with `[Description("...")]`

```csharp
public class CatalogueRoles : IRoles
{
    public enum Accounts
    {
        [Description("View Accounts.")]
        View,
        [Description("Edit Accounts.")]
        Edit,
        [Description("Delete Accounts.")]
        Delete,
    }

    public string ResourceName => "Catalogue";
    public string DisplayName => "Catalogue";
}
```

### 6.2 Authorization Layers

1. **Controller level (Declarative):** `[RequireRole(Roles.Entity.Operation)]` on each action method
2. **Service level (Imperative):** `authorisationService.AssertUserHasRoleAsync(role)` for granular operation-level checks (e.g., different roles for create vs edit vs delete within the same save method)

### 6.3 Frontend Route Authorization

- Routes include a `role` property that gates access
- Roles are mirrored as TypeScript constants (e.g., `BookingRoles.OutsideBroadcast.View`)

---

## 7. Error Handling

### 7.1 Backend Error Handling

- Use `InvalidDomainOperationException` for domain validation errors
- Use static helper methods for common checks:
  - `InvalidDomainOperationException.ThrowIfNull(value, "message")`
  - `InvalidDomainOperationException.ThrowIfNegativeOrZero(value, "message")`
- Use null-coalescing throw pattern for not-found scenarios:
  ```csharp
  ?? throw new InvalidDomainOperationException($"Entity with Id {id} not found.");
  ```
- Authorization exceptions thrown by `AssertUserHasRoleAsync()` bubble up to middleware
- Controllers do **not** wrap calls in try/catch; the framework middleware handles error responses

### 7.2 Frontend Error Handling

- Wrap API calls in `try/catch` within `taskRunner.run()`
- Display user-facing errors via `notifications.addDanger()`
- Display success messages via `notifications.addSuccess()`

---

## 8. Testing Standards

### 8.1 Backend Testing

- **Framework:** xUnit
- **Test class:** Implements `IAsyncLifetime` for async setup/teardown
- **Naming convention:** `[MethodName]_Should[ExpectedBehavior]_When[Condition]`
- **Attributes:** `[Fact]` for single tests, `[Theory]` for parameterized tests
- Use `[MemberNotNull]` on initialization helper methods for null-safety
- Tests use a `UnitTestHelper` with an in-memory DbContext

```csharp
[Fact]
public async Task SaveAccountAsync_ShouldUpdateAccount_WhenAccountExists()
{
    this.Initialise();

    Account existingAccount = new Account
    {
        Code = "EDIT123",
        Name = "Original Name",
        TrackingState = TrackingState.Added,
    };

    this.UnitTestHelper.DbContext.Accounts.Add(existingAccount);
    await this.UnitTestHelper.DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

    existingAccount.Name = "Updated Name";
    existingAccount.TrackingState = TrackingState.Modified;

    AccountLookup result = Assert.IsType<AccountLookup>(
        await this.CatalogueCommandService.SaveAccountAsync(existingAccount));

    Assert.Equal("Updated Name", result.Name);
}
```

---

## 9. Styling Standards

### 9.1 Approach

- **SCSS** with variable-based theming
- **Bootstrap 5** for grid and base components
- Centralized variables in `Variables.scss`

### 9.2 File Organization

- Global styles and variables in `App/Styles/`
- Component-specific styles in `[Module]/Styles/`
- Style files named to match their component: `Sidebar.scss`, `Buttons.scss`

### 9.3 Conventions

- Import `Variables.scss` in component stylesheets for access to theme variables
- Use SCSS nesting for component-scoped selectors
- Use defined color variables (`$offWhite`, `$mediumBlue`, `$darkBlue`) rather than hardcoded values
- Use layout variables (`$menu-width`, `$footer-height`) for consistent spacing

---

## 10. Configuration & Environment

### 10.1 Backend Configuration Hierarchy

Configuration is loaded in the following order (later sources override earlier):

1. `appsettings.json` (base)
2. `appsettings.{Environment}.json` (Development, Production, etc.)
3. Custom layers (DevStaging, Docker)
4. User secrets (development only)
5. Environment variables
6. Azure Key Vault
7. Command-line arguments

### 10.2 Environment Files

| File | Purpose |
|------|---------|
| `appsettings.json` | Base/shared configuration |
| `appsettings.Development.json` | Local development settings |
| `appsettings.DevStaging.json` | Shared dev staging environment |
| `appsettings.Docker.json` | Docker container overrides |
| `appsettings.Staging.json` | Staging environment |
| `appsettings.Production.json` | Production environment |

### 10.3 Project-Level Settings

| Setting | Value |
|---------|-------|
| Target Framework | .NET 8.0 |
| C# Language Version | 12.0 |
| Nullable Reference Types | Enabled |
| Implicit Usings | Disabled |
| TypeScript Target | ES2015 |
| TypeScript Strict Mode | Enabled |
| Experimental Decorators | Enabled |

### 10.4 Editor Configuration

- **Indentation:** 2 spaces
- **Line endings:** CRLF
- **Encoding:** UTF-8
- Configured via `.editorconfig` at the solution root

### 10.5 NuGet Package Management

- Centralized version management via `Directory.Packages.props`
- Single source of truth for all NuGet dependency versions across projects

---

## Appendix: Quick Reference

### Backend File Creation Checklist

When adding a new entity/feature:

1. **Entity** — `Models/[Feature]/[Entity].cs` extending `ModelBase<T>` with appropriate interfaces
2. **Lookup DTO** — `Models/[Feature]/Queries/[Entity]Lookup.cs`
3. **Criteria** — `Models/[Feature]/Queries/[Entity]Criteria.cs` with `MatchesCriteria()`
4. **DbSet** — Add `DbSet<Entity>` property to `ModelDbContext`
5. **Migration** — Generate EF Core migration
6. **Command Service Interface** — `Services/[Feature]/I[Feature]CommandService.cs`
7. **Command Service** — `Services/[Feature]/[Feature]CommandService.cs`
8. **Query Service Interface** — `Services/[Feature]/I[Feature]QueryService.cs`
9. **Query Service** — `Services/[Feature]/[Feature]QueryService.cs`
10. **Command Controller** — `Controllers/[Feature]/[Feature]CommandController.cs`
11. **Query Controller** — `Controllers/[Feature]/[Feature]QueryController.cs`
12. **Roles** — Add enum to appropriate `[Feature]Roles.cs`
13. **DI Registration** — Register services in `StartupExtensions.cs`
14. **Tests** — Add tests in corresponding `.Tests` project

### Frontend File Creation Checklist

When adding a new view/feature:

1. **Model** — `Models/[Feature]/[Entity].ts` extending `ModelBase`
2. **Command API Client** — `ApiClients/[Feature]/[Feature]CommandApiClient.ts`
3. **Query API Client** — `ApiClients/[Feature]/[Feature]QueryApiClient.ts`
4. **ViewModel** — `Views/[Feature]/[Feature]VM.ts` extending `ViewModelBase`
5. **View Component** — `Views/[Feature]/[Feature]View.tsx` with `@observer`
6. **Styles** — `Styles/[Feature].scss`
7. **Type Registration** — Add service identifiers to `[Module]Types.ts`
8. **Route** — Add to `[Module]Routes.ts` (MenuRoutes or PureRoutes)
9. **DI Binding** — Register API clients and services in module setup


### Other standards to apply

# C\#

This style guide is for C# code developed internally at Singular, and is the default style for C# code at Singular.

Note that many of these rules will be automatically applied for you provided that you have correctly configured [Visual Studio](./DevelopmentStandards/VisualStudio2022.md) and [Code Analysis](./DevelopmentStandards/CodeAnalysis.md) within your project.

## Formatting guidelines

### Naming rules

Naming rules follow [Microsoft's C# naming guidelines](https://docs.microsoft.com/en-us/dotnet/standard/design-guidelines/naming-guidelines). Where Microsoft's naming guidelines are unspecified (e.g. private and local variables), rules are taken from the [CoreFX C# coding guidelines](https://github.com/dotnet/runtime/blob/master/docs/coding-guidelines/coding-style.md).

Rule summary:

#### Code

* Names of classes, methods, enumerations, public fields, public properties, namespaces, const: `PascalCase`.
* Names of local variables, parameters: `camelCase`.
* Names of private, protected, internal and protected internal fields and properties: `camelCase`.
* Naming convention is unaffected by modifiers such as static, readonly, etc.
* For casing, a "word" is anything written without internal spaces, including acronyms. For example, `MyRpc` instead of `MyRPC`.
* Names of interfaces start with `I`, e.g. `IInterface`.

#### Files

* Filenames and directory names are `PascalCase`, e.g. `MyFile.cs`.
* Where possible the file name should be the same as the name of the main class in the file, e.g. `MyClass.cs`.
* In general, prefer one core class per file.

### Organization

* Modifiers occur in the following order: `public protected internal private new abstract virtual override sealed static readonly extern unsafe volatile async`.
* Namespace `using` declarations go at the top, inside namespaces. `using` import order is alphabetical, apart from `System` imports which always go first.
* Class member ordering:
  * Group class members in the following order:
    * Nested classes, enums, delegates and events.
    * Static, const and readonly fields.
    * Fields and properties.
    * Constructors and finalizers.
    * Methods.
  * Within each group, elements should be in the following order:
    * Public.
    * Internal.
    * Protected internal.
    * Protected.
    * Private.
  * Where possible, group interface implementations together.

### Whitespace rules

* A maximum of one statement per line.
* A maximum of one assignment per statement.
* Indentation of 2 spaces, no tabs.
* Column limit: 100.
* A single break before opening brace.
* A single line break between closing brace and `else`.
* Braces used even when optional.
* Space after `if/for/while` etc., and after commas.
* No space after an opening parenthesis or before a closing parenthesis.
* No space between a unary operator and its operand. One space between the operator and each operand of all other operators.
* Line continuations are indented 2 spaces.
* Line breaks with braces (e.g. list initializers, lambdas, object initializers, etc) do not count as continuations.
* For function definitions and calls, if the arguments do not all fit on one line they should be broken up onto multiple lines, with each subsequent line aligned with the first argument. If there is not enough room for this, arguments may instead be placed on subsequent lines with a four space indent. The code example below illustrates this.

### Example

```csharp
namespace MyNamespace                               // Namespaces are PascalCase.
{
  using System;                                     // `using` goes at the top, inside the namespace.

  public interface IMyInterface                     // Interfaces start with `I`
  {
    public int Calculate(float value, float exp);   // Methods are PascalCase and space after comma.
  }

  public enum MyEnum                                // Enumerations are PascalCase.
  {
    Yes,                                            // Enumerators are PascalCase.
    No,
  }

  public class MyClass                              // Classes are PascalCase.
  {
    public bool NoCounting = false;                 // Field initializers are encouraged.
    private class Results
    {
      public int NumNegativeResults = 0;
      public int NumPositiveResults = 0;
    }
    private Results results;                        // Private member variables are camelCase.
    public static int NumTimesCalled = 0;
    public const int Bar = 100;                     // const are PascalCase.
    private int[] someTable = {                     // Container initializers use a 2 space indent.
      2, 3, 4,
    }

    public MyClass()
    {
      results = new Results {
        NumNegativeResults = 1,                     // Object initializers use a 2 space indent.
        NumPositiveResults = 1,
      };
    }

    public int CalculateValue(int mulNumber)
    {                                               // A single line break before opening brace.
      var resultValue = Foo * mulNumber;            // Local variables are camelCase.
      NumTimesCalled++;
      Foo += Bar;

      if (!NoCounting)                              // No space after unary operator and space after `if`.
      {
        if (resultValue < 0)                        // Braces used even when optional and spaces around comparison operator.
        {
          _results.NumNegativeResults++;
        }
        else if (resultValue > 0)                   // A single line break between brace and else.
        {
          _results.NumPositiveResults++;
        }
      }

      return resultValue;
    }

    public void ExpressionBodies()
    {
      // For simple lambdas, fit on one line if possible, no brackets or braces required.
      Func<int, int> increment = x => x + 1;

      // Closing brace aligns with opening brace.
      Func<int, int, long> difference1 = (x, y) =>
      {
        long diff = (long)x - y;
        return diff >= 0 ? diff : -diff;
      };

      // If defining after a continuation line break, indent the whole body.
      Func<int, int, long> difference2 =
          (x, y) => 
          {
            long diff = (long)x - y;
            return diff >= 0 ? diff : -diff;
          };

      // Inline lambda arguments also follow these rules. Prefer a leading newline before groups of arguments if they include lambdas.
      CallWithDelegate(
          (x, y) => 
          {
            long diff = (long)x - y;
            return diff >= 0 ? diff : -diff;
          });
    }

    void DoNothing() {}                             // Empty blocks may be concise.

    // If possible, wrap arguments by aligning newlines with the first argument.
    void AVeryLongFunctionNameThatCausesLineWrappingProblems(int longArgumentName,
                                                             int p1, int p2) {}

    // If aligning argument lines with the first argument does not fit, or is difficult to read, wrap all arguments on new lines with a 2 space indent.
    void AnotherLongFunctionNameThatCausesLineWrappingProblems(
      int longArgumentName, int longArgumentName2, int longArgumentName3) {}

    void CallingLongFunctionName() {
      int veryLongArgumentName = 1234;
      int shortArg = 1;
      // If possible, wrap arguments by aligning newlines with the first argument.
      AnotherLongFunctionNameThatCausesLineWrappingProblems(shortArg, shortArg,
                                                            veryLongArgumentName);
      // If aligning argument lines with the first argument does not fit, or is difficult to read, wrap all arguments on new lines with a 2 space indent.
      AnotherLongFunctionNameThatCausesLineWrappingProblems(
        veryLongArgumentName, veryLongArgumentName, veryLongArgumentName);
    }
  }
}
```

## C# coding guidelines

### Constants

* Variables and fields that can be made `const` should always be made `const`.
* If `const` isn't possible, `readonly` can be a suitable alternative.
* Prefer named constants to magic numbers.

### IEnumerable vs IList vs IReadOnlyList

* For inputs use the most restrictive collection type possible, for example `IReadOnlyCollection / IReadOnlyList / IEnumerable` as inputs to methods when the inputs should be immutable.
* For outputs, if passing ownership of the returned container to the owner, prefer `IList` over `IEnumerable`. If not transferring ownership, prefer the most restrictive option.

### Generators vs containers

* Use your best judgement, bearing in mind:
  * Generator code is often less readable than filling in a container.
  * Generator code can be more performant if the results are going to be processed lazily, e.g. when not all the results are needed.
  * Generator code that is directly turned into a container via `ToList()` will be less performant than filling in a container directly.
  * Generator code that is called multiple times will be considerably slower than iterating over a container multiple times.

### Property styles

* For single line read-only properties, prefer expression body properties (`=>`) when possible.
* For everything else, use the older `{ get; set; }` syntax.

### Expression body syntax

For example:

```csharp
int SomeProperty => someProperty
```

* Judiciously use expression body syntax in lambdas and properties.
* Don't use on method definitions. This will be reviewed when C# 7 is live, which uses this syntax heavily.
* As with methods and other scoped blocks of code, align the closing with the first character of the line that includes the opening brace. See sample code for examples.

### Structs and classes

* Structs are very different from classes:
  * Structs are always passed and returned by value.
  * Assigning a value to a member of a returned struct doesn't modify the original - e.g. `transform.position.x = 10` doesn't set the transform's position.x to 10; `position` here is a property that returns a `Vector3` by value, so this just sets the x parameter of a copy of the original.
* Almost always use a class.
* Consider struct when the type can be treated like other value types - for example, if instances of the type are small and commonly short-lived or are commonly embedded in other objects. Good examples include Vector3, Quaternion and Bounds.
* Note that this guidance may vary from team to team where, for example, performance issues might force the use of structs.

### Lambdas vs named methods

* If a lambda is non-trivial (e.g. more than a couple of statements, excluding declarations), or is reused in multiple places, it should probably be a named method.

### Field initializers

* Field initializers are generally encouraged.

### Extension methods

* Only use an extension method when the source of the original class is not available, or else when changing the source is not feasible.
* Only use an extension method if the functionality being added is a 'core' general feature that would be appropriate to add to the source of the original class.
  * Note - if we have the source to the class being extended, and the maintainer of the original class does not want to add the function, prefer not using an extension method.
* Only put extension methods into core libraries that are available everywhere - extensions that are only available in some code will become a readability issue.
* Be aware that using extension methods always obfuscates the code, so err on the side of not adding them.

### ref and out

* Use `out` for returns that are not also inputs.
* Place `out` parameters after all other parameters in the method definition.
* `ref` should be used rarely, when mutating an input is necessary.
* Do not use `ref` as an optimisation for passing structs.
* Do not use `ref` to pass a modifiable container into a method. `ref` is only required when the supplied container needs be replaced with an entirely different container instance.

### LINQ

* In general, prefer single line LINQ calls and imperative code, rather than long chains of LINQ. Mixing imperative code and heavily chained LINQ is often hard to read.
* Prefer member extension methods over SQL-style LINQ keywords - e.g. prefer `myList.Where(x)` to `myList where x`.
* Avoid `Container.ForEach(...)` for anything longer than a single statement.

### Array vs List

* In general, prefer `List<>` over arrays for public variables, properties, and return types (keeping in mind the guidance on `IList` / `IEnumerable` / `IReadOnlyList` above).
* Prefer `List<>` when the size of the container can change.
* Prefer arrays when the size of the container is fixed and known at construction time.
* Prefer array for multidimensional arrays.
* Note:
  * array and `List<>` both represent linear, contiguous containers.
  * Similar to C++ arrays vs `std::vector`, arrays are of fixed capacity, whereas `List<>` can be added to.
  * In some cases arrays are more performant, but in general `List<>` is more flexible.

### Folders and file locations

* Be consistent with the project.
* Prefer a flat structure where possible.

### Use of tuple as a return type

* In general, prefer a named class type over `Tuple<>`, particularly when returning complex types.

### String interpolation vs `String.Format()` vs `String.Concat` vs `operator+`

* In general, use whatever is easiest to read, particularly for logging and assert messages.
* Be aware that chained `operator+` concatenations will be slower and cause significant memory churn.
* If performance is a concern, `StringBuilder` will be faster for multiple string concatenations.

### `using`

* Generally, don't alias long typenames with `using`. Often this is a sign that a `Tuple<>` needs to be turned into a class.
  * e.g. `using RecordList = List<Tuple<int, float>>` should probably be a named class instead.
* Be aware that `using` statements are only file scoped and so of limited use. Type aliases will not be available for external users.

### Object Initializer syntax

For example:

```csharp
var x = new SomeClass
{
  Property1 = value1,
  Property2 = value2,
};
```

* Object Initializer Syntax is fine for 'plain old data' types.
* Avoid using this syntax for classes or structs with constructors.
* If splitting across multiple lines, indent one block level.

### Namespace naming

* In general, namespaces should be no more than 2 levels deep.
* Don't force file/folder layout to match namespaces.
* For shared library/module code, use namespaces. For leaf 'application' code, such as `unity_app`, namespaces are not necessary.
* New top-level namespace names must be globally unique and recognizable.

### Default values/null returns for structs

* Prefer returning a 'success' boolean value and a struct `out` value.
* Where performance isn't a concern and the resulting code significantly more readable (e.g. chained null conditional operators vs deeply nested if statements) nullable structs are acceptable.

### Removing from containers while iterating

C# (like many other languages) does not provide an obvious mechanism for removing items from containers while iterating. There are a couple of options:

* If all that is required is to remove items that satisfy some condition, `someList.RemoveAll(somePredicate)` is recommended.
* If other work needs to be done in the iteration, `RemoveAll` may not be sufficient. A common alternative pattern is to create a new container outside of the loop, insert items to keep in the new container, and swap the original container with the new one at the end of iteration.

### Calling delegates

* When calling a delegate, use `Invoke()` and use the null conditional operator - e.g. `SomeDelegate?.Invoke()`. This clearly marks the call at the callsite as 'a delegate that is being called'. The null check is concise and robust against threading race conditions.

### The `var` keyword

* Use of var is encouraged if it aids readability by avoiding type names that are noisy, obvious, or unimportant.
* Encouraged:
  * When the type is obvious - e.g. `var apple = new Apple();`, or `var request = Factory.Create<HttpRequest>();`
  * For transient variables that are only passed directly to other methods - e.g. `var item = GetItem(); ProcessItem(item);`
* Discouraged:
  * When working with basic types - e.g. `var success = true;`
  * When working with compiler-resolved built-in numeric types - e.g. `var number = 12 * ReturnsFloat();`
  * When users would clearly benefit from knowing the type - e.g. `var listOfItems = GetList();`

### Attributes

* Attributes should appear on the line above the field, property, or method they are associated with, separated from the member by a newline.
* Multiple attributes should be separated by newlines. This allows for easier adding and removing of attributes, and ensures each attribute is easy to search for.

### Argument Naming

When the meaning of a function argument is nonobvious, consider one of the following remedies:

* If the argument is a literal constant, and the same constant is used in multiple function calls in a way that tacitly assumes they're the same, use a named constant to make that constraint explicit, and to guarantee that it holds.
* Consider changing the function signature to replace a `bool` argument with an `enum` argument. This will make the argument values self-describing.
* Replace large or complex nested expressions with named variables.
* Consider using [Named Arguments](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/named-and-optional-arguments) to clarify argument meanings at the call site.
* For functions that have several configuration options, consider defining a single class or struct to hold all the options and pass an instance of that. This approach has several advantages. Options are referenced by name at the call site, which clarifies their meaning. It also reduces function argument count, which makes function calls easier to read and write. As an added benefit, call sites don't need to be changed when another option is added.

Consider the following example:
```csharp
// Bad - what are these arguments?
DecimalNumber product = CalculateProduct(values, 7, false, null);
```
versus:
```csharp
// Good
ProductOptions options = new ProductOptions();
options.PrecisionDecimals = 7;
options.UseCache = CacheUsage.DontUseCache;
DecimalNumber product = CalculateProduct(values, options, completionDelegate: null);
```

---

## Other References

- [Copilot Instructions](.github/copilot-instructions.md)
- [Backend Instructions](.github/backend-instructions.md)
- [Frontend Instructions](.github/frontend-instructions.md)
- [Neo Instructions](.github/neo-instructions.md)
- [SQL Instructions](.github/sql-instructions.md)
- [Pull Request Template](.github/pull_request_template.md)