# EtfSA Roadmap

Future work items and architectural improvements under consideration. Items here are not yet prioritised or scheduled — they represent ideas surfaced during code reviews, team discussions, and development.

---

## Architecture

### Multi-Tenancy
Introduce multi-tenant support across the platform.

### Structured Logging with Serilog
Replace the custom `GlobalApiLog` database logging pattern with Serilog structured logging. The current approach manually inserts API call logs (endpoint, request/response JSON) into a `GlobalApiLogs` table via `IntegrationsCommandService.LogGlobalApiCallAsync()`. Serilog with a database sink would provide a consistent, framework-level approach with support for log levels, filtering, correlation IDs, and multiple output sinks. This would also open the door to unified logging across all integrations (TAU, Hyphen, etc.), not just TAU API calls.

### Cancellation Token Consistency
Adopt a project-wide policy on `CancellationToken` propagation. Currently inconsistent — some async methods accept tokens, others don't. Should be all-or-nothing for clarity.

### DTO Usage Review
Review the use of DTOs across the solution. Some areas use dedicated DTOs where passing entities directly may suffice. Needs team alignment on when DTOs are warranted vs unnecessary abstraction.

### BackgroundServices Layer Extraction
The `ServiceScheduleCommandService` and `ServiceScheduleQueryService` currently live in `Core.Api` rather than `Core.App` due to a circular dependency (`BackgroundServices` references `Core.App`). A future refactor could extract `BackgroundServicesDbContext` into a shared project to break the cycle and restore proper DDD layering.

---

## Code Quality

### Query Service Caching
Add caching to frequently-called query services (e.g. `MaintenanceQueryService`, `KycddWebhookOrchestrationService`) where appropriate. Needs profiling to identify hot paths and justify the added complexity.

### InvestorReportBuilder Refactor
The switch logic in `InvestorReportBuilder` (line ~68) could be refactored into a cleaner pattern (e.g. strategy pattern or dictionary dispatch). Low priority but would improve readability.

### Audit Trail Model Review
Review all models for consistent implementation of `IAuditTrailModifiedEntity` and related interfaces. For example, `ServerProgramJob` may be missing audit trail support. Should be done as a single pass across all entities.

### `datetime2` Precision
Consider specifying explicit precision on `datetime2` columns (e.g. `datetime2(3)`) for consistency. Would require a DB migration.

---

## Housekeeping

### `CoreDbContextDesignTimeFactory` Review
Determine if `CoreDbContextDesignTimeFactory` is still needed or can be removed.

### `.gitignore` Cleanup
Review `.gitignore` line 197 — unknown entry that may be stale or unnecessary.

### Delete `EtfSA.Core.Api.http`
Remove the `EtfSA.Core.Api.http` file if it is no longer used for API testing.
