---
applyTo: "**/*.ts,**/*.tsx"
---

# Frontend Standards

## TypeScript/React Standards

### Formatting Guidelines

#### File Organization

- **One class/component per file** - Each file should contain a single primary class or component
- **File naming conventions**:
  - Components/Views: PascalCase (e.g., `HeaderPanel.tsx`, `ManageDealersView.tsx`)
  - Models: PascalCase (e.g., `BankFile.ts`, `AppConfig.ts`)
  - Services: PascalCase (e.g., `AppService.ts`, `RouteService.ts`)
  - Utilities: PascalCase (e.g., `ClientUtils.ts`)

#### Import Organization

Imports should be organized in the following order:
1. External React libraries
2. Neo framework imports
3. Third-party libraries
4. Local types and models
5. Local components
6. Local services
7. Local styles

**Example:**
```typescript
import React from 'react';
import { observer } from 'mobx-react';
import { Neo, NeoGrid } from '@singularsystems/neo-react';
import { Model, Validation } from '@singularsystems/neo-core';
import { CatalogueColumn } from '@singularsystems/neo-react-services';
import Dealer from '../../../Models/Dealers/Dealer';
import ManageDealersVM from '../ManageDealersVM';
import ClientModals from '../../Modals/ClientModals';
```

#### Whitespace and Indentation

- **Indentation**: Use 4 spaces (configured in the .code-workspace file)
- **Line breaks**: Use single blank lines to separate logical sections
- **No trailing whitespace**
- **End files with a newline**

#### Code Structure

- **JSX Formatting**: 
  - Self-closing tags for components without children: `<Component />`
  - Multi-line JSX should be wrapped in parentheses
  - Properly indent nested elements

**Example:**
```tsx
return (
    <div>
        {!isTerminalSelected ?
            <TerminalSearchComponent viewTerminal={viewTerminal} /> :
            <TerminalComponent
                viewModel={viewModel.terminalComponentVM}
                backToSearch={viewModel.backToSearch}
            />
        }
    </div>
)
```

#### String Formatting

- **Use double quotes** for strings in JSX attributes
- **Omit parentheses** for string JSX attribute values
- **Template literals** preferred for string interpolation

#### Comments

- **JSDoc comments** for public methods and classes
- **Inline comments** for complex logic explanation
- **TODO comments** should include context

### TypeScript Coding Guidelines

#### TypeScript Configuration

The project uses strict TypeScript settings:
- `strict: true` - Enable all strict type checking options
- `noImplicitAny: true` - Raise error on expressions with implied 'any' type
- `noImplicitThis: true` - Raise error on 'this' with implied 'any' type
- `noImplicitReturns: true` - Report error when not all code paths return a value
- `strictNullChecks: true` - Enable strict null checks
- `forceConsistentCasingInFileNames: true` - Enforce consistent file name casing

#### Type Annotations

- **Explicit types** for class properties
- **Type inference** acceptable for simple variable assignments
- **Nullable properties** - use `type | null` syntax.

**Example:**
```typescript
public bankFileId: number = 0;

@Attributes.Integer()
public genNo: number = 0;

@Rules.StringLength(100)
public header: string | null = null;
```

#### Type Mapping

Neo requires type decorators on properties for most data types. This is required for deserialising (e.g. converting JSON strings to date instances), and for some UI components (e.g. should a number allow decimals or not).

Here are some examples (mapping from c# types):
- `int id` property - no annotation required.
- `string` - no annotation required.
- `int` - number with `@Attributes.Integer()` decorator.
- `decimal` - number with `@Attributes.Float()` decorator.
- `DateTime` - Date with `@Attributes.Date()` decorator
    - Use `@Attributes.Date(Misc.TimeZoneFormat.None)` for properties that are stored as `date` (without time) in the database.
- `Nested types` - Use `@Attributes.ChildObject(Type)` to specify the type.
- `bool?` - Use `@Attributes.NullableBoolean()` for tri-state checkboxes.
- `nullable int` - Use `@Attributes.Nullable()` with `@Attributes.Integer()` together.

#### Classes and Interfaces

##### Class Definition

- **Default exports** for models and main components
- **Named exports** for utilities and services
- **PascalCase** for class names
- **Static typeName** property for models extending ModelBase

**Example:**
```typescript
export default class BankFile extends ModelBase {
    static typeName = "BankFile";

    constructor() {
        super();
        this.makeObservable();
    }
}
```

##### React Components

- **Class components** extending `React.Component` or `Views.ViewBase`
- **Observer decorator** from mobx-react for components using observables
- **Props interfaces** prefixed with 'I' (e.g., `IDealerComponentProps`)

**Example:**
```tsx
interface IDealerComponentProps {
    viewModel: ManageDealersVM;
}

@observer
export default class DealerComponent extends React.Component<IDealerComponentProps> {
    constructor(props: IDealerComponentProps) {
        super(props);
    }

    public render() {
        // Implementation
    }
}
```

##### View Components

- Extend `Views.ViewBase<TViewModel, TParams>`
- Define static params property
- Implement `viewParamsUpdated()` method

**Example:**
```tsx
class TerminalsParams {
    // Params definition
}

@observer
export default class TerminalsView extends Views.ViewBase<ManageTerminalsVM, TerminalsParams> {
    public static params = new TerminalsParams();

    constructor(props: unknown) {
        super("Terminals", ManageTerminalsVM, props);
    }

    protected viewParamsUpdated() { }

    public render() {
        // Implementation
    }
}
```

#### Decorators

The codebase extensively uses decorators for:

- **Property validation**: `@Rules.StringLength()`, `@Rules.Required()`
- **Reactive components**: `@observer`

**Example:**
```typescript
export class AppConfig extends AppServices.ConfigModel {
    @Rules.StringLength(100)
    @Rules.Required()
    public apiPath: string = "";

    @Attributes.Integer()
    public genNo: number = 0;
}
```

#### Null and Undefined Handling

- Use optional chaining `?.` for potentially undefined values
- Use nullish coalescing `??` for default values

**Example:**
```typescript
const authStatus = dealer?.lookup.dealerAuthStatus;
const name = dealer.dealerName ?? "Unknown";
```

#### Module System

- **ES6 modules**: Use `import`/`export`
- **Module resolution**: Node-style (`moduleResolution: "node"`)
- **Absolute imports** for cross-module dependencies
- **Relative imports** for local files

#### Dependency Injection

- Define types in dedicated `*Types.ts` files
- Bind services in `*Module.ts` files
- Use singleton scope for services: `.inSingletonScope()`

**Example:**
```typescript
const AppModule = new AppServices.Module("App", container => {
    container.bind(Types.App.Config).to(AppConfig).inSingletonScope();
    container.bind(Types.App.Services.AppLayout).to(AppLayout).inSingletonScope();
});
```

#### Async/Await

- **Prefer async/await** over promise chains

**Example:**
```typescript
async function init() {
    const config = await AppService.get(Types.Neo.Config.ConfigService).loadConfig();
    // Additional async operations
}
```

#### Access Modifiers

- **public** for component methods and properties (can be explicit or implicit)
- **private** for internal component state and helpers
- **protected** for methods intended for override in subclasses

#### Naming Conventions

- **Variables**: camelCase (e.g., `selectedDealer`, `isTerminalSelected`)
- **Functions/Methods**: camelCase (e.g., `saveDealer()`, `backToSearch()`)
- **Classes**: PascalCase (e.g., `BankFile`, `AppService`)
- **Constants**: camelCase or UPPER_SNAKE_CASE for true constants
- **Interfaces**: PascalCase with 'I' prefix (e.g., `IDealerComponentProps`)
- **Type aliases**: PascalCase
- **Enums**: PascalCase for enum name, PascalCase for members

#### Variable Declarations

- **const** for immutable bindings (preferred)
- **let** for mutable variables
- **Never use var**

#### Arrow Functions vs Regular Functions

- **Arrow functions** for callbacks and short inline functions
- **Regular functions** for component methods
- **Avoid arrow functions in JSX** when configured

#### Loops

Use `for x of` style loops instead of `ForEach` callback style loops.

#### Boolean Logic

- Use **explicit boolean checks** for clarity when appropriate
- **Truthiness checks** acceptable for null/undefined checking

**Example:**
```typescript
if (!isTerminalSelected) { }
if (dealer?.isInactive) { }
```

#### Model Validation

- Extend `ModelBase` for domain models
- Override `addBusinessRules()` for custom validation
- Implement `toString()` for meaningful object representation

**Example:**
```typescript
protected static addBusinessRules(rules: Validation.Rules<BankFile>) {
    super.addBusinessRules(rules);
}

public toString(): string {
    if (this.isNew || !this.header) {
        return "New bank file";
    } else {
        return this.header;
    }
}
```

#### Error Handling

- Avoid try-catch blocks in domain code.
- Do not use console.log.
- `TaskRunner` handles exceptions from api clients, and displays them for you.

#### Calling the API

- All HTTP calls should use axios.
- All HTTP calls should be done in methods of an `ApiClient` class.
- Use `TaskRunner` to wrap calls to the api.
- Do not check for a 200 response when using axios or `TaskRunner`, non 200 responses throw an exception.
- Wrap api calls with `AxiosUtils.catchErrors` if custom error handling is required.

#### React Best Practices

- **Avoid inline styles** - use CSS/SCSS classes
- **Inline styles** may be used for specific values like widths. 
- **Extract complex JSX** into separate components, or separate methods within the class.
- **Prefer functional composition** over inheritance where appropriate

#### Service Access Pattern

- Access services via `AppService.get(Types....)` pattern.
- For services or viewmodels:
    - When nesting a viewmodel inside another viewmodel, use the registerViewModel call. e.g. `this.registerViewModel(EmployeeDetailVM, { initialise: true });`
- For Domain models:
    - Do not store service references in class properties.
    - Access services in methods of the class.

#### Type Safety

- **No explicit any** unless absolutely necessary (enforced by `noImplicitAny`)
- Use **generic types** for reusable components
- Define **proper return types** for functions
- Use **union types** for multiple possible types
- Use **type guards** for runtime type checking

#### Code Comments and Documentation

- Document **public APIs** with JSDoc comments
- Add **inline comments** for complex business logic
- Keep comments **up-to-date** with code changes

---

## Neo UI Component Reference

This section documents how to use Neo React UI components. For working examples, see the Neo project example ReactDemoSite.

### View & ViewModel (MVVM Pattern)

Every page in the app follows the MVVM pattern with a **View** (`.tsx`) and **ViewModel** (`VM.ts`).

#### ViewModel

- Extend `Views.ViewModelBase`
- Make sure to call `this.makeObservable();` in VM constructor.
- Inject services via constructor using `AppService.get(Types.X.Y)`
- Override `initialise()` for async setup logic (called automatically)
- Override `dispose()` to clean up reactions and subscriptions

```typescript
import { Views } from '@singularsystems/neo-react';
import { AppService, Types } from '../../Services/AppService';

export default class MyEntityVM extends Views.ViewModelBase {

    constructor(
        taskRunner = AppService.get(Types.Neo.TaskRunner),
        public notifications = AppService.get(Types.Neo.UI.GlobalNotifications)) {

        super(taskRunner);
        this.makeObservable();
    }

    public selectedItem: MyEntity | null = null;

    public items = new List(MyEntity);

    public async initialise() {
        // Load initial data here
        await this.taskRunner.waitFor(this.loadData());
    }

    private async loadData() {
        // API call to fetch data
    }

    public dispose() {
        // Clean up reactions, auto runners, etc.
    }
}
```

#### View

- Extend `Views.ViewBase<TViewModel>` (or `Views.ViewBase<TViewModel, TParams>` with view params)
- Constructor calls `super(viewName, ViewModelType, props)`
- Access the VM via `this.viewModel`
- Use `@observer` decorator when using MobX observables in render

```tsx
import { Neo, Views } from '@singularsystems/neo-react';
import { observer } from 'mobx-react';
import MyEntityVM from './MyEntityVM';

@observer
export default class MyEntityView extends Views.ViewBase<MyEntityVM> {

    constructor(props: unknown) {
        super("My Entities", MyEntityVM, props);
    }

    public render() {
        const viewModel = this.viewModel;
        return (
            <div>
                <Neo.Card title="My Entities">
                    {/* content */}
                </Neo.Card>
            </div>
        );
    }
}
```

#### Page Leave Confirmation

Override `onLeave()` to warn users about unsaved changes:

```typescript
public onLeave() {
    if (this.viewModel.hasUnsavedChanges) {
        return "Are you sure you want to leave without saving?";
    }
    return undefined;
}
```

### View Parameters (URL State)

Use view parameters to synchronise view state with the URL, enabling bookmarking, breadcrumbs, and browser back/forward navigation.

1. Define a params class with properties returning `{}` (or `{ required: true }`, `{ isQuery: true }`).
2. Pass as second generic argument to `ViewBase`.
3. Add a static `params` property.
4. Read/write params in `viewParamsUpdated()` and event handlers.

```tsx
class DetailParams {
    public entityId = { required: true }  // URL segment parameter
    public tab = { isQuery: true }        // Query string parameter (?tab=details)
}

@observer
export default class MyDetailView extends Views.ViewBase<MyDetailVM, DetailParams> {
    public static params = new DetailParams();

    constructor(props: unknown) {
        super("Detail", MyDetailVM, props);
    }

    protected viewParamsUpdated() {
        // Read parameter values. Always read in this method, not directly from the URL.
        const entityId = this.viewParams.entityId.asNullableInt();
        this.viewModel.loadEntity(entityId);

        // Set the breadcrumb description
        if (this.viewModel.selectedEntity) {
            this.viewParams.entityId.description = this.viewModel.selectedEntity.name;
        }
    }

    private selectEntity(entityId: number) {
        // Do NOT set viewModel state directly. Set the view parameter,
        // which triggers viewParamsUpdated() to synchronise state.
        this.viewParams.entityId.value = entityId;
    }
}
```

**Key rules:**
- Always read parameter values in `viewParamsUpdated()`, not elsewhere.
- When the user clicks a button to change state, set the view parameter value (not the VM property directly). This keeps the URL and view state in sync for browser back/forward.
- Use `this.viewParams.paramName.description` to set breadcrumb text.

### Navigation

Use the `navigation` helper on a view (or resolve from DI) to navigate between views:

```typescript
// Navigate to a view
this.navigation.navigateToView(MyDetailView);

// Navigate with parameters
this.navigation.navigateToView(MyDetailView, { entityId: 123 });

// Get path for use in a link
<Neo.Link to={this.navigation.getPathForView(MyDetailView)}>View Details</Neo.Link>
```

### Data Binding

Neo uses **property instances** (`model.meta.property`) for two-way data binding. This is the cornerstone of all form controls.

- `bind={model.meta.property}` - Two-way binding (editable)
- `display={model.meta.property}` - Read-only display

```tsx
// Two-way binding - user can edit
<Neo.Input bind={viewModel.model.meta.firstName} />
<Neo.FormGroup bind={viewModel.model.meta.firstName} />

// Read-only display
<Neo.FormGroup display={viewModel.model.meta.firstName} />

// The value is also directly accessible
<span>You typed: {viewModel.model.firstName}</span>
```

### Neo.Card

Container component for grouping content with an optional title and header elements.

```tsx
<Neo.Card title="Section Title" icon="info"
    headerElements={<Neo.Button size="sm" onClick={viewModel.refresh}>Refresh</Neo.Button>}>
    <p>Card content here.</p>
</Neo.Card>
```

### Neo.GridLayout

Responsive grid layout that wraps children in Bootstrap columns. Each direct child becomes a column.

```tsx
// Default: 2 columns on medium+, 1 on small
<Neo.GridLayout>
    <div>Column 1</div>
    <div>Column 2</div>
</Neo.GridLayout>

// Custom column counts per breakpoint
<Neo.GridLayout md={2} lg={3} xl={4}>
    <div>Item 1</div>
    <div>Item 2</div>
    <div>Item 3</div>
</Neo.GridLayout>

// With shared form group props (aligns labels across inline form groups)
<Neo.GridLayout formGroupProps={{ xs: 4, md: 12, lg: 4 }}>
    <div>
        <Neo.FormGroupInline bind={model.meta.firstName} />
        <Neo.FormGroupInline bind={model.meta.lastName} />
    </div>
</Neo.GridLayout>
```

### Neo.FormGroup

Combines a label and editor. The label text comes from the property name or `@Attributes.Display("Label")`.

```tsx
// Standard form group (label above editor)
<Neo.FormGroup bind={viewModel.model.meta.email} />

// With manual label
<Neo.FormGroup bind={viewModel.model.meta.email} label="Email Address" prependText="fa-at" />

// Inline (label beside editor, specify label width breakpoints)
<Neo.FormGroupInline xs={4} md={12} lg={4} bind={viewModel.model.meta.name} />

// Floating label (label as placeholder, floats on focus)
<Neo.FormGroupFloating bind={viewModel.model.meta.name} />
```

### Editors & Input Types

Neo determines the editor type from the data type of the bound property. You can override with the `input` prop.

```tsx
// Text input (default for string)
<Neo.Input bind={model.meta.name} placeholder="Enter name..." />

// Password
<Neo.Input bind={model.meta.password} input={{ type: "password" }} />

// Multiline text
<Neo.Input bind={model.meta.description} input={{ rows: 3 }} />

// Checkbox (automatic for boolean)
<Neo.FormGroup bind={model.meta.isActive} />

// Switch toggle
<Neo.FormGroup bind={model.meta.isActive} input={{ type: "switch" }} />

// Tri-state checkbox (requires @Attributes.NullableBoolean() on property)
<Neo.FormGroup bind={model.meta.approvalStatus} />

// Disabled / Read-only
<Neo.FormGroup bind={model.meta.name} isDisabled={true} />
<Neo.FormGroup bind={model.meta.name} isReadOnly={true} />

// Append / Prepend icons and components
<Neo.Input bind={model.meta.search} prependText="fa-search"
    append={<Neo.Button variant="secondary" isOutline onClick={onClear}>Clear</Neo.Button>} />
```

### Dropdown Selects

#### Basic dropdown (Neo.DropDown / Neo.FormGroup with `select`)

For short, static lists.

```tsx
// Simple items array (first numeric prop = value, first string prop = display)
<Neo.FormGroup bind={model.meta.statusId} select={{ items: statusItems }} />

// With explicit members
<Neo.FormGroup bind={model.meta.countryId}
    select={{ items: countries, displayMember: "name", valueMember: "countryId" }} />

// From enum
<Neo.DropDown bind={model.meta.priority} select={{ items: EnumHelper.asList(Priority) }} />

// Allow null selection
<Neo.DropDown bind={model.meta.statusId} select={{ items: statusItems, allowNulls: true }} />

// Async data source (shows loading spinner until loaded)
// In VM:  countryDataSource = new Data.ApiClientDataSource(apiClient.getCountries);
<Neo.FormGroup bind={model.meta.countryId} select={{ itemSource: viewModel.countryDataSource }} />
```

#### Auto-complete dropdown (Neo.AutoCompleteDropDown)

For long lists, async search, and multi-select.

```tsx
// Async search
<Neo.AutoCompleteDropDown
    itemSource={viewModel.apiClient.searchCountries}
    bind={model.meta.countryId}
    bindDisplay={model.meta.countryName} />

// With default items that show before searching
<Neo.AutoCompleteDropDown
    itemSource={viewModel.apiClient.searchCountries}
    bind={model.meta.countryId}
    bindDisplay={model.meta.countryName}
    items={viewModel.popularCountries} />

// Multi-select
<Neo.AutoCompleteDropDown
    itemSource={viewModel.apiClient.searchCountries}
    bindItems={model.meta.selectedItems}
    bindIds={model.selectedIds} />

// Wrap in FormGroup for label + validation
<Neo.FormGroup>
    <Neo.AutoCompleteDropDown
        itemSource={viewModel.apiClient.searchCountries}
        bind={model.meta.countryId}
        bindDisplay={model.meta.countryName} />
</Neo.FormGroup>
```

**Model pattern for async dropdowns:**
```typescript
@Rules.Required()
selectedCountryId: number | null = null;

// Display name is client-only, decorated with NoTracking so it's not serialised
@Attributes.NoTracking(Misc.SerialiseType.FullOnly)
selectedCountryName: string | null = null;
```

#### Radio List

```tsx
// From enum
<Neo.RadioList bind={model.meta.priority} radioList={{ enumType: Priority }} />

// Inline (horizontal)
<Neo.FormGroup bind={model.meta.priority} radioList={{ enumType: Priority, inline: true }} />

// Boolean radio list
<Neo.RadioList bind={model.meta.isSell}
    radioList={{ items: [{ id: false, text: "Buy" }, { id: true, text: "Sell" }], inline: true }} />
```

### Enums

Use `EnumHelper` to decorate enums with display names and descriptions:

```typescript
export enum Priority { Low = 0, Medium = 1, High = 2 }

EnumHelper.decorateEnum(Priority, e => {
    e.describe(Priority.Low, "Low", "Not urgent");
    e.describe(Priority.Medium, "Medium", "Normal priority");
    e.describe(Priority.High, "High", "Requires immediate attention");
});
```

### Data Grid (NeoGrid)

Display tabular data with sorting, buttons, and custom rendering.

```tsx
<NeoGrid.Grid items={viewModel.items} keyProperty="entityId">
    {(item, meta) => (
        <NeoGrid.Row>
            <NeoGrid.Column display={meta.name} />
            <NeoGrid.Column display={meta.startDate} />
            <NeoGrid.Column display={meta.status} label="Status" />
            <NeoGrid.Column label="Custom">
                {item.isActive ? "Active" : "Inactive"}
            </NeoGrid.Column>
            <NeoGrid.ButtonColumn
                showDefaultButtonText
                buttonSize="sm"
                viewButton={{ onClick: () => viewModel.selectItem(item) }}
                deleteButton={{ onClick: () => viewModel.deleteItem(item) }}
            />
        </NeoGrid.Row>
    )}
</NeoGrid.Grid>
```

**Editable grid:**
```tsx
<NeoGrid.Grid items={viewModel.items}>
    {(item, meta) => (
        <NeoGrid.Row>
            <NeoGrid.Column bind={meta.name} />
            <NeoGrid.Column bind={meta.quantity} />
            <NeoGrid.Column bind={meta.statusId}
                select={{ items: viewModel.statuses }} />
        </NeoGrid.Row>
    )}
</NeoGrid.Grid>
```

### Paging

Use `Data.PageManager` for server-side paging with sorting and filtering.

**ViewModel:**
```typescript
public pageCriteria = new MyCriteria();
public pageManager = new Data.PageManager(this.pageCriteria, MyLookup, this.apiClient.getPagedList, {
    pageSize: 15,
    sortColumn: "name",
    sortAscending: true,
    fetchInitial: true,
    taskRunner: this.taskRunner,
});
```

**View:**
```tsx
<Neo.Pager pageManager={viewModel.pageManager}>
    <NeoGrid.Grid items={viewModel.pageManager}>
        {(item, meta) => (
            <NeoGrid.Row>
                <NeoGrid.Column display={meta.name} sort />
                <NeoGrid.Column display={meta.status} sort />
            </NeoGrid.Row>
        )}
    </NeoGrid.Grid>
</Neo.Pager>
```

### Buttons

```tsx
// Basic variants
<Neo.Button>Default</Neo.Button>
<Neo.Button variant="primary">Primary</Neo.Button>
<Neo.Button variant="danger" isOutline>Delete</Neo.Button>
<Neo.Button variant="light" size="sm">Small</Neo.Button>

// With icon
<Neo.Button icon="add" variant="primary">Add New</Neo.Button>
<Neo.Button icon="arrow-left" variant="light" size="sm">Back</Neo.Button>

// Dropdown menu button
<Neo.Button text="Actions"
    menuItems={[
        { text: "Edit", data: "edit" },
        { text: "Delete", data: "delete" }
    ]}
    onClick={(e, data) => viewModel.handleAction(data)} />

// Submit button inside a form
<Neo.Button isSubmit variant="primary">Save</Neo.Button>
```

### Forms & Validation

#### Neo.Form

Wrap form groups in `Neo.Form` for submit handling and validation display.

```tsx
<Neo.Form model={viewModel.model}
    onSubmit={() => viewModel.save()}
    onInvalid={(e, justValidated) => {
        if (!justValidated) {
            ModalUtils.showMessage("Error", "Please fix validation errors.");
        }
    }}>

    <Neo.FormGroup bind={viewModel.model.meta.firstName} />
    <Neo.FormGroup bind={viewModel.model.meta.lastName} />
    <Neo.Button isSubmit variant="primary">Save</Neo.Button>
</Neo.Form>
```

#### Validation Rules on Models

```typescript
export default class MyEntity extends ModelBase {
    static typeName = "MyEntity";

    constructor() {
        super();
        this.makeObservable();
    }

    @Rules.Required()
    public name: string = "";

    @Rules.Required()
    @Rules.StringLength(100)
    public description: string = "";

    @Attributes.Integer()
    public quantity: number = 0;

    protected addBusinessRules(rules: Validation.Rules<MyEntity>) {
        super.addBusinessRules(rules);

        // Fail rule (blocks save)
        rules.failWhen(c => c.quantity <= 0, "Quantity must be greater than zero.");

        // Warning rule (does not block save)
        rules.warnWhen(c => c.quantity > 1000, "Quantity seems unusually high.");

        // Info rule
        rules.infoWhen(c => !c.description, "Consider adding a description.");

        // Rule on multiple properties (shows error on all listed properties)
        rules.failWhen(c => c.endDate < c.startDate, "End date must be after start date.")
            .onProperties(c => [c.startDate, c.endDate]);
    }
}
```

#### Validation Display Mode

Control when validation errors appear:

```typescript
// On the form
<Neo.Form model={model} validationDisplayMode={Validation.DisplayMode.AfterBlur}>

// Options:
// Validation.DisplayMode.AfterBlur   - Show after field loses focus (default)
// Validation.DisplayMode.Always      - Show immediately
// Validation.DisplayMode.AfterSubmit - Show only after first submit attempt
// Validation.DisplayMode.Never       - Never show inline
```

### Modals

```typescript
// Simple message
ModalUtils.showMessage("Title", "Your changes have been saved.");

// Yes/No confirmation
const confirmed = await ModalUtils.showYesNo("Confirm", "Are you sure you want to delete?");

// Yes/No/Cancel
const result = await ModalUtils.showYesNoCancel("Save", "Save changes before leaving?");

// Custom modal using Neo.Modal
<Neo.Modal title="Edit Entity"
    show={viewModel.showEditModal}
    onClose={() => viewModel.showEditModal = false}
    acceptButton={{ text: "Save", onClick: () => viewModel.save() }}>
    <Neo.FormGroup bind={viewModel.editModel.meta.name} />
    <Neo.FormGroup bind={viewModel.editModel.meta.description} />
</Neo.Modal>
```

### Tabs

```tsx
<Neo.Tabs>
    <Neo.Tab header="Details" icon="info">
        <Neo.FormGroup bind={model.meta.name} />
        <Neo.FormGroup bind={model.meta.description} />
    </Neo.Tab>
    <Neo.Tab header="History" icon="history">
        <NeoGrid.Grid items={viewModel.historyItems}>
            {/* grid content */}
        </NeoGrid.Grid>
    </Neo.Tab>
    <Neo.Tab header="Settings" icon="settings" onHeaderClick={() => viewModel.loadSettings()}>
        {/* lazily loaded content */}
    </Neo.Tab>
</Neo.Tabs>
```

### Alerts & Notifications

```typescript
// Toast notifications via global notifications service
viewModel.notifications.addSuccess("Record saved successfully.");
viewModel.notifications.addDanger("Failed to save record.");
viewModel.notifications.addWarning("Some fields were not filled in.");
viewModel.notifications.addInfo("Data has been refreshed.");

// Inline alert in JSX
<Neo.Alert variant="info">This record is read-only because it has been completed.</Neo.Alert>
```

### Loading & TaskRunner

The TaskRunner manages loading state and error handling for async operations.

**In a ViewModel:**
```typescript
// The view will automatically show a loading indicator while the task runs
public async loadData() {
    await this.taskRunner.run(async () => {
        const result = await this.apiClient.getEntities();
        this.items.set(result.data);
    });
}

// Or use waitFor for simpler cases
await this.taskRunner.waitFor(this.apiClient.getEntities());
```

**In a View:**
```tsx
// Show loading bar bound to the view's task runner
<Neo.Loader task={viewModel.taskRunner} />
```

### Transitions

Animate between different content panels:

```tsx
<Neo.TransitionContainer>
    <Neo.TransitionPanel isVisible={!viewModel.selectedItem}>
        {/* List view */}
        <NeoGrid.Grid items={viewModel.items}>
            {/* ... */}
        </NeoGrid.Grid>
    </Neo.TransitionPanel>
    <Neo.TransitionPanel isVisible={viewModel.selectedItem}>
        {selectedItem => (
            /* Detail view - selectedItem is non-null here */
            <div>
                <Neo.Button onClick={() => viewModel.selectedItem = null} icon="arrow-left">Back</Neo.Button>
                <Neo.FormGroup display={selectedItem.meta.name} />
            </div>
        )}
    </Neo.TransitionPanel>
</Neo.TransitionContainer>
```

### Observing Model Property Changes

#### Inside a model (OnChanged decorator)

```typescript
export class FilterCriteria extends ModelBase {
    static typeName = "FilterCriteria";

    constructor() {
        super();
        this.makeObservable();
    }

    @Attributes.OnChanged<FilterCriteria>(c => c.onCategoryChanged)
    public categoryId: number | null = null;

    // Debounce text input by 500ms
    @Attributes.OnChanged<FilterCriteria>(c => c.onSearchChanged, false, 500)
    public search: string = "";

    private onCategoryChanged(oldValue: number | null) {
        // React to category selection change immediately
    }

    private onSearchChanged(oldValue: string) {
        // React to search text change after 500ms delay
    }
}
```

#### Outside a model (onAnyPropertyChanged)

Preferred for triggering searches from criteria models. Automatically delays for text inputs but fires immediately for dropdowns.

```typescript
// In ViewModel
public criteria = new FilterCriteria();

public async initialise() {
    this.autoDispose(this.criteria.onAnyPropertyChanged(() => {
        // This fires when any property on criteria changes.
        // Text properties are delayed; dropdown properties fire immediately.
        this.search();
    }));
}
```

#### Using MobX reaction directly

For fine-grained control over which properties to observe:

```typescript
import { reaction, IReactionDisposer } from 'mobx';

private disposer?: IReactionDisposer;

public async initialise() {
    this.disposer = reaction(
        () => ({ search: this.criteria.search, categoryId: this.criteria.categoryId }),
        (result) => { this.performSearch(result); }
    );
}

public dispose() {
    this.disposer?.();
}
```

### Route Definitions

Define routes in a routes file, following the `IAppMenuItem` and `IAppRoute` interfaces:

```typescript
export const myMenuItems: IAppMenuItem[] = [
    {
        name: "Entities",
        path: "/entities",
        component: EntityListView,
        icon: "list",
    },
    {
        name: "Entity Detail",
        path: "/entities/:entityId",
        component: EntityDetailView,
        // Not shown in menu, accessed via navigation
    },
];
```

Use `Routing.MenuRoute` to define menu items that navigate to the same view with different initial parameters:

```typescript
{
    ...entityBaseRoute,
    icon: "list",
    children: categories.map(cat =>
        new Routing.MenuRoute(
            entityBaseRoute,
            { name: cat.name },
            { categoryId: cat.id }
        )
    ),
}
```