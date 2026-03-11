# VB to C# Migration - Audit & Prioritized Roadmap

## Context

The legacy system (`EtfSA.Neo/`) is built on VB.NET / .NET 4.8 / CSLA framework with 347 VB files across 4 projects. A modern replacement is being built in `Server/EtfSA.Domain/` using C# / .NET 9.0 / EF Core / DDD with bounded contexts per CODING_STANDARDS.md.

The database (`EtfSA_Neo_Dev`) has **105 tables**, **~300 stored procedures**, and **10 views**.

---

## Current State: 82 of 105 tables have C# models

| Bounded Context | C# Models | Layers Built | Status |
|---|---|---|---|
| **Core** | 6 (User + 5 infra) | All | Done — Phase 5a added ServerProgram/Job/Log, SystemSetting/Value |
| **Security** | 9 | All (Api/App/Contracts/Models) | Done |
| **Investors** | 11 | All (Api/App/Contracts/Models) | Done — Phase 2 complete |
| **Maintenance** | 39 | All (Api/App/Contracts/Models) | Done |
| **Trades** | 6 | All (Api/App/Contracts/Models) | Done — Phase 3 complete |
| **Integrations** | 6 | All (App/Contracts/Models) | Done — Phase 4 complete |
| **BackgroundServices** | 5 (via Core.Models) | Infrastructure (5a) | In Progress — Phase 5a complete |
| **Reporting** | 0 | Skeleton | Needs everything |

---

## Dependency Graph

```
Core ──────────────────────────────────────────────┐
  │                                                 │
Security (done)                                     │
  │                                                 │
Maintenance.Models ─────────────────────────────────┤
  │                    │                            │
  │                    │                            │
Investors ─────────────┤                            │
  │                    │                            │
  │                    │                            │
Trades ────────────────┘                            │
  │                                                 │
Integrations (GlobalAPI/Hyphen wrappers)            │
  │                                                 │
BackgroundServices ─────────────────────────────────┘
  │
Reporting (independent, lowest priority)
```

Key dependency: **Trades.Models** references both **Maintenance.Models** AND **Investors.Models**.

---

## Prioritized Roadmap

### Phase 1: Maintenance - Complete the App/Contracts/Api layers
**Why first:** 4 downstream contexts depend on Maintenance reference data. Models already exist.

**Phase 1a - Add 7 missing models** -- DONE (commit cf2b82cc6)
- [x] Created BankBranch, CallType, DebitOrderFrequency, AllowedCommunicationPreferenceType, Document, DocumentLock, MarketPrice models
- [x] Added 7 new DbSets to MaintenanceDbContext with table mappings and relationship configurations

**Phase 1b - Add lookup DTOs for all entities** -- DONE (commit cf2b82cc6)
- [x] Created 18 new lookup DTOs: BankAccountType, CommunicationPreferenceType, Country, DocumentType, InvestorSource, InvestorStatus, InvestorType, PaymentMethod, PortfolioType, Province, SourceOfFunds, TradeType, BankBranch, CallType, DebitOrderFrequency, AllowedCommunicationPreferenceType, MarketPrice
- [x] Total lookups now: 35 (17 existing + 18 new)

**Phase 1c - Expand MaintenanceRoles** -- DONE
- [x] Added 36 role enums (View/Edit/Delete) for all entities — total 39 role enums covering every Maintenance entity

**Phase 1d - Complete service interfaces and implementations** -- DONE
- [x] Extended IMaintenanceCommandService with save/delete for all 39 entities (was 14, added 25)
- [x] Extended IMaintenanceQueryService with lookups for all 39 entities (was 18, added 21)
- [x] Refactored MaintenanceCommandService with generic helpers (InsertOrUpdateAsync, DeleteByIdAsync, SaveSimpleEntityAsync) to reduce duplication
- [x] Implemented all new methods in both services

**Phase 1e - Complete controller endpoints** -- DONE (commit d6f562339)
- [x] Added 36 save + 36 delete command endpoints (78 total, covering all 39 entities)
- [x] Added 36 lookup query endpoints with filtered support (bank branches by bank, provinces by country, etc.)
- [x] All endpoints wired with RequireRole attributes using the role enums from Phase 1c

**Note:** App/Contracts/Api layers already existed with partial implementations (3 entities fully wired). EF Core migrations deferred until database sync point.

**Phase 1f - Refactor to coding standards** -- DONE
- [x] Fix import ordering in all Maintenance files (`Microsoft.*` before `EtfSA.*` per section 3.9)
- [x] Convert expression-body methods (`=>`) to block-body (`return`) in MaintenanceCommandService (~30 methods)
- [x] Create 5 missing Lookup DTOs: AssetClassLookup, InstrumentPortfolioTypeLookup, ModelPortfolioInstrumentLookup, DocumentLookup, DocumentLockLookup
- [x] Update return types from raw entities to Lookup DTOs in contracts/services/controllers for those 5 entities
- [x] Add `[JsonIgnore]` to navigation collections: PortfolioType.InstrumentPortfolioTypes, Country.Provinces, InstrumentPortfolioType.Instrument
- [x] Rename `InvestorHistoryStatus.StatusId` → `InvestorHistoryStatusId` (PK naming convention)
- [x] Add `[MaxLength]` to: FAQ.Question, FAQ.Answer, CommunicationType.EmailTemplate, CommunicationType.SmsTemplate
- [x] Remove unused `IAuthorisationService` injection from MaintenanceCommandService (controller-level `[RequireRole]` is sufficient)
- [x] Fix lines exceeding 100-char column limit in controllers and services
- [x] Add missing `OrderBy` on AllowedCommunicationPreferenceType lookup query
- [x] Standardize delete return values — all Save methods should return `null` on delete per section 5.3

**Tables covered:** ~39 tables

---

### Phase 2: Investors - Complete the child entity models
**Why second:** Core business entity, blocks Trades and Background Services.

**Existing state:** 5 models (Investor, Portfolio, InvestorBankDetail, InvestorBankDetailDocument, InvestorDocument), full CRUD services, 17 controller endpoints, 4 role groups, 4 lookup/criteria classes.

**Phase 2a - Add 11 missing models** -- DONE (commit pending)
- [x] Add 3 models from VB source: InvestorForeignTax, InvestorHistory, InvestorLink
- [x] Add 3 models from DB schema investigation: InvestorChangeLog, InvestorStatusHistory, InvestorOriginalLog
- [x] DB investigation completed: 5 tables (InvestorRequiredDocumentType, InvestorSimulatedPortfolio, InvestorStatement, InvestorEODBalance, InvestorTypeStatus) **do not exist** in database
- [x] Add 6 new DbSets to InvestorsDbContext with table mappings and relationship configurations

**Phase 2b - Add lookup DTOs for new entities** -- DONE
- [x] Created InvestorForeignTaxLookup
- [x] Created InvestorHistoryLookup + InvestorHistoryCriteria
- [x] Created InvestorLinkLookup + InvestorLinkCriteria
- [x] Created InvestorStatusHistoryLookup

**Phase 2c - Expand InvestorsRoles** -- DONE
- [x] Added ForeignTax (View/Edit/Delete), History (View only), Links (View/Edit/Delete), StatusHistory (View only) role enums

**Phase 2d - Extend service interfaces and implementations** -- DONE
- [x] Extended IInvestorQueryService with 5 new methods (GetForeignTaxesForInvestor, GetHistoryForInvestor, GetHistoryPaged, GetLinksForInvestor, GetStatusHistoryForInvestor)
- [x] Extended IInvestorCommandService with 4 new methods (SaveForeignTax, DeleteForeignTax, SaveLink, DeleteLink, MoveInvestorUser)
- [x] Implemented all methods using EF Core LINQ (no raw SQL)

**Phase 2e - Add controller endpoints** -- DONE
- [x] Added 6 query endpoints (foreign-taxes, history, history/search/paged, links, status-history, check-duplicates)
- [x] Added 6 command endpoints (foreign-tax POST/DELETE, link POST/DELETE, update-fica-status, move-user)
- [x] All endpoints wired with RequireRole attributes

**Phase 2f - Implement business logic SPs** -- DONE
- [x] `cmdUpdateFicaStatus` → `IFicaService.UpdateFicaStatusAsync()` (updates FICA fields + inserts InvestorStatusHistory)
- [x] `cmdCheckForDuplicates` → `IInvestorQueryService.CheckForDuplicatesAsync()` (checks EmailAddress, IDNo, UserName)
- [x] `cmdMoveInvestorUser` → `IInvestorCommandService.MoveInvestorUserAsync()` (transfers user ID with transaction)

**Note:** DB investigation revealed 5 of 8 tables do not exist. Only 3 tables (InvestorStatusHistory, InvestorChangeLog, InvestorOriginalLog) were found and modeled. All SPs migrated using EF Core LINQ only.

**Tables covered:** +6 tables (total ~67, not 71 as 5 tables don't exist)

---

### Phase 2g: Investors - Code standards refactoring -- DONE
**Why now:** Phase 2 entity files deviate from Phase 1 patterns and CODING_STANDARDS.md. Should be fixed before further phases to prevent pattern drift.

**Findings from code review:**

1. **Wrong ModelBase import source** (6 entity files) — POTENTIALLY CRITICAL
   - Phase 2 uses `using Neo.Model;` / `using Neo.Model.AuditTrail;`
   - Phase 1 uses `using EtfSA.Core.Models.Infrastructure;`
   - Project defines its OWN `ModelBase<T>`, `ITemporalEntity`, `IAuditTrailEntity` in `EtfSA.Core.Models.Infrastructure`
   - `Neo.Model` NuGet v10.0.101 may define different types with the same names
   - Could cause runtime failures with `ApplyChanges`/`SaveChanges` if types don't match

2. **Import position inconsistency** (6 entity files) — IMPORTANT
   - Phase 2: `using ...` before `namespace ...;` (global scope)
   - Phase 1: `namespace ...;` before `using ...` (namespace-scoped)

3. **Missing XML doc comments** (6 entity files) — IMPORTANT
   - Phase 1 entities have `/// <summary>` on every property
   - Phase 2 entities only have `// Section comments`

4. **Fully-qualified cross-context types** (4 entity files) — IMPORTANT
   - Phase 2: `EtfSA.Maintenance.Models.Models.Country?` inline
   - Phase 1: `using EtfSA.Maintenance.Models.Models;` then short name

5. **Missing explicit System imports** (6 entity files) — MINOR
   - Phase 1 has explicit `using System;`, Phase 2 relies on implicit usings

6. **Phase 1 query methods missing `AsNoTracking()`** (7 methods) — MINOR
   - Phase 2 correctly uses `AsNoTracking()` on read-only queries
   - Phase 1 methods don't — should be added for consistency and performance

**Files requiring changes:**
- `EtfSA.Investors.Models/Models/InvestorForeignTax.cs`
- `EtfSA.Investors.Models/Models/InvestorHistory.cs`
- `EtfSA.Investors.Models/Models/InvestorLink.cs`
- `EtfSA.Investors.Models/Models/InvestorStatusHistory.cs`
- `EtfSA.Investors.Models/Models/InvestorChangeLog.cs`
- `EtfSA.Investors.Models/Models/InvestorOriginalLog.cs`
- `EtfSA.Investors.App/Services/InvestorQueryService.cs` (Phase 1 AsNoTracking fix)

**PK naming deviation** (documented, not changing):
- `InvestorChangeLog.ChangeLogId` and `InvestorOriginalLog.OriginalLogId` don't follow `[EntityName]Id` convention but match existing DB column names.

**Tables covered:** 0 (refactoring only)

---

### Phase 2h: Investors - Neo analyzer warning cleanup -- DONE
**Why now:** After Phase 1f/2g refactoring, running the build with Neo.Analyzers v10.0.101 revealed remaining style/usage warnings in the Investors.App layer.

**Fixes applied:**

- **NEO2200** (14 methods) — Removed `async`/`await` and `.ConfigureAwait(false)` from methods that only return a single `Task<T>` directly. Affected: `GetInvestorAsync`, `GetInvestorByIdNumberAsync`, `GetInvestorsAsync`, `GetInvestorsPagedAsync`, `GetPortfolioAsync`, `GetPortfoliosForInvestorAsync`, `GetPortfoliosAsync`, `GetBankDetailsForInvestorAsync`, `GetDocumentsForInvestorAsync`, `GetForeignTaxesForInvestorAsync`, `GetHistoryForInvestorAsync`, `GetHistoryPagedAsync`, `GetLinksForInvestorAsync`, `GetStatusHistoryForInvestorAsync`
  - **Key gotcha:** Removing `async`/`await` requires also removing `.ConfigureAwait(false)` — it returns `ConfiguredTaskAwaitable<T>` not `Task<T>`
- **NEO1717/1724** — Renamed short lambda parameters across both service files:
  - `InvestorQueryService`: `bd`→`ibd`, `d`→`id`, `ft`→`ift`, `h`→`ih`, `sh`→`ish`
  - `InvestorCommandService`: `d`→`investorDocument`
- **NEO0023** — Added `/// <param>` XML doc comments to primary constructors in `InvestorQueryService`, `InvestorCommandService`, and `FicaService`
- **NEO0016** — Deleted placeholder `Class1.cs` scaffold file from `EtfSA.Investors.App`

**Result:** 0 errors, 0 warnings

**Tables covered:** 0 (refactoring only)

---

# Phase 3: Trades — Build the Full Bounded Context -- DONE

## Context

Phases 1 (Maintenance) and 2 (Investors) are complete — 67 of 105 tables modeled. Phase 3 builds out the Trades bounded context, which depends on both Maintenance and Investors being done. The Trades context currently has 2 models (TradeBatch, TradeRequest), a DbContext, 1 lookup, and 1 criteria class. Everything else is placeholder `Class1.cs` files.

**Completed:** commit `8d4e89c4e` (feat) + `9e9e00d32` (refactor/standards)

From VB exploration, 4 additional tables need models: RecurringTradeRequest, RecurringTradeRequestDetail, Cart, CartDetail. The VB code places Cart under Investors, but functionally carts are trade staging — they belong in the Trades bounded context (Trades.Models already references Investors.Models for PortfolioId).

Complex trade workflow logic (cart-to-trade conversion, Global API submission, balance checking, tax-free limits) depends on Integrations (Phase 4) and BackgroundServices (Phase 5). Phase 3 focuses on CRUD operations and batch cancellation only.

---

## Sub-Phases

### Phase 3a — Add 4 new models + update TradesDbContext

**New models** (in `EtfSA.Trades.Models/Models/`):

1. **RecurringTradeRequest.cs** — from `RecurringTradeRequest.vb`
   - PK: `RecurringTradeRequestId`
   - FKs: `PortfolioId` (Investors), `DebitOrderFrequencyId` (Maintenance)
   - Properties: `EscalationPercentage` (decimal), `DebitOrderDay` (int), `StartDate` (DateTime?), `EndDate` (DateTime?), `SubmittedDateTime` (DateTime?), `CancelSubmittedDateTime` (DateTime?)
   - Implements: `ITemporalEntity`
   - Collection: `RecurringTradeRequestDetails`
   - Indexes: `(PortfolioId)`, `(DebitOrderFrequencyId)`

2. **RecurringTradeRequestDetail.cs** — from `RecurringTradeRequestDetail.vb`
   - PK: `RecurringTradeRequestDetailId`
   - FKs: `RecurringTradeRequestId`, `InstrumentId` (Maintenance)
   - Properties: `Amount` (decimal 18,2)
   - Implements: `ITemporalEntity`
   - Index: `(RecurringTradeRequestId)`

3. **Cart.cs** — from `Cart.vb`
   - PK: `CartId`
   - FKs: `PortfolioId` (Investors), `SourceOfFundsId` (Maintenance)
   - Properties: `SourceOfFundsDescription` (string? MaxLength 80), `InvestmentType` (int), `PaymentMethodId` (int), `DebitOrderDay` (int?)
   - Implements: `ITemporalEntity`
   - Collection: `CartDetails`
   - Index: `(PortfolioId)`

4. **CartDetail.cs** — from `CartDetail.vb`
   - PK: `CartDetailId`
   - FKs: `CartId`, `InstrumentId` (Maintenance)
   - Properties: `Amount` (decimal 18,2)
   - Implements: `ITemporalEntity`
   - Index: `(CartId)`

**TradesDbContext updates:**
- Add 4 new DbSets
- Add `ToTable()` mappings: `RecurringTradeRequests`, `RecurringTradeRequestDetails`, `Carts`, `CartDetails`
- Configure 1:N relationships with cascade delete: RecurringTradeRequest→Details, Cart→CartDetails
- Add `[JsonIgnore]` on all navigation properties per coding standards

**Files to modify:**
- `EtfSA.Trades.Models/Models/RecurringTradeRequest.cs` (new)
- `EtfSA.Trades.Models/Models/RecurringTradeRequestDetail.cs` (new)
- `EtfSA.Trades.Models/Models/Cart.cs` (new)
- `EtfSA.Trades.Models/Models/CartDetail.cs` (new)
- `EtfSA.Trades.Models/TradesDbContext.cs` (edit)

**Also fix existing models:**
- `TradeBatch.cs` line 101: Add `[JsonIgnore]` to `TradeRequests` collection (missing per coding standards, same issue found in Phase 1f review)

---

### Phase 3b — Add lookup DTOs and criteria classes

**New lookups** (in `EtfSA.Trades.Models/Queries/`):

1. **TradeRequestLookup.cs** — missing for existing entity
   - Properties: TradeRequestId, TradeBatchId, InstrumentName, RequestDateTime, NoOfUnits, Amount, Percentage, SubmittedDateTime, CancelledDateTime, IsSubmitted, IsCancelled, SelfLink

2. **RecurringTradeRequestLookup.cs**
   - Properties: RecurringTradeRequestId, PortfolioId, DebitOrderFrequencyName, EscalationPercentage, DebitOrderDay, StartDate, EndDate, SubmittedDateTime, CancelSubmittedDateTime, DetailCount

3. **RecurringTradeRequestDetailLookup.cs**
   - Properties: RecurringTradeRequestDetailId, RecurringTradeRequestId, InstrumentName, Amount

4. **CartLookup.cs**
   - Properties: CartId, PortfolioId, SourceOfFundsName, InvestmentType, PaymentMethodId, DebitOrderDay, DetailCount

5. **CartDetailLookup.cs**
   - Properties: CartDetailId, CartId, InstrumentName, Amount

**New criteria:**

6. **RecurringTradeRequestCriteria.cs**
   - Filters: PortfolioId, IsSubmitted, IsActive (EndDate == null), DebitOrderFrequencyId

**Files:** 6 new files in `EtfSA.Trades.Models/Queries/`

---

### Phase 3c — Create TradesRoles

**File:** `EtfSA.Trades.App/TradesRoles.cs` (new)

Follow InvestorsRoles pattern (static class + const string):

- `TradeBatches` — View, Edit, Delete
- `TradeRequests` — View, Edit, Delete
- `RecurringTradeRequests` — View, Edit, Delete
- `Carts` — View, Edit, Delete

---

### Phase 3d — Build service interfaces (Contracts)

**Files** (in `EtfSA.Trades.Contracts/Services/`):

1. **ITradesQueryService.cs**
   - `GetTradeBatchAsync(int tradeBatchId)` → `TradeBatch?`
   - `GetTradeBatchLookupsPagedAsync(PageRequest<TradeBatchCriteria>)` → `PageResult<TradeBatchLookup>`
   - `GetTradeRequestsForBatchAsync(int tradeBatchId)` → `IReadOnlyList<TradeRequestLookup>`
   - `GetRecurringTradeRequestsForPortfolioAsync(int portfolioId)` → `IReadOnlyList<RecurringTradeRequestLookup>`
   - `GetRecurringTradeRequestDetailsAsync(int recurringTradeRequestId)` → `IReadOnlyList<RecurringTradeRequestDetailLookup>`
   - `GetCartsForPortfolioAsync(int portfolioId)` → `IReadOnlyList<CartLookup>`
   - `GetCartDetailsAsync(int cartId)` → `IReadOnlyList<CartDetailLookup>`

2. **ITradesCommandService.cs**
   - `SaveTradeBatchAsync(TradeBatch)` → `TradeBatchLookup?`
   - `DeleteTradeBatchAsync(int tradeBatchId)` → `Task`
   - `CancelTradeBatchAsync(int tradeBatchId, string reason)` → `Task` (sets CancelledDateTime + CancelledReason on batch and all child requests)
   - `SaveTradeRequestAsync(TradeRequest)` → `TradeRequestLookup?`
   - `DeleteTradeRequestAsync(int tradeRequestId)` → `Task`
   - `SaveRecurringTradeRequestAsync(RecurringTradeRequest)` → `RecurringTradeRequestLookup?`
   - `DeleteRecurringTradeRequestAsync(int id)` → `Task`
   - `SaveCartAsync(Cart)` → `CartLookup?`
   - `DeleteCartAsync(int cartId)` → `Task`
   - `SaveCartDetailAsync(CartDetail)` → `CartDetailLookup?`
   - `DeleteCartDetailAsync(int cartDetailId)` → `Task`

---

### Phase 3e — Build service implementations (App)

**Files** (in `EtfSA.Trades.App/Services/`):

1. **TradesQueryService.cs** — implements ITradesQueryService
   - Primary constructor with TradesDbContext
   - All queries use `AsNoTracking()`
   - Project to lookup DTOs via `.Select()`
   - Include navigations for name resolution (TradeType, PaymentMethod, Instrument, etc.)

2. **TradesCommandService.cs** — implements ITradesCommandService
   - Primary constructor with TradesDbContext
   - Standard `ApplyChanges`/`SaveChangesAsync`/`AcceptChanges` pattern
   - `CancelTradeBatchAsync`: load batch + include requests, set CancelledDateTime/Reason on all, save
   - Save methods return null on delete per section 5.3
   - Block-body methods (no expression-body)

---

### Phase 3f — Build controllers + StartupExtensions + cleanup

**Files:**

1. **TradesQueryController.cs** (in `EtfSA.Trades.Api/Controllers/`)
   - `[Route("api/trades")]`, `[ApiController]`
   - Endpoints per section 5.2 conventions (GET for single, POST for lookups/paged)
   - `[RequireRole]` on each action

2. **TradesCommandController.cs** (in `EtfSA.Trades.Api/Controllers/`)
   - Save: `[HttpPost("trade-batch")]`, `[HttpPost("trade-request")]`, etc.
   - Delete: `[HttpDelete("trade-batch/{tradeBatchId}")]`, etc.
   - Cancel: `[HttpPost("trade-batch/{tradeBatchId}/cancel")]` (special action)
   - `[RequireRole]` on each action

3. **StartupExtensions.cs** (in `EtfSA.Trades.App/`)
   - `AddTradesServices(IServiceCollection, IConfiguration)` extension method
   - Register `TradesDbContext` with SQL Server
   - Register `ITradesCommandService` → `TradesCommandService` (Scoped)
   - Register `ITradesQueryService` → `TradesQueryService` (Scoped)

4. **Delete placeholder files:**
   - `EtfSA.Trades.Api/Class1.cs`
   - `EtfSA.Trades.App/Class1.cs`
   - `EtfSA.Trades.Contracts/Class1.cs`
   - `EtfSA.Trades.Models/Class1.cs`

---

## Key Patterns to Follow

| Pattern | Reference File |
|---|---|
| Entity model structure | `EtfSA.Trades.Models/Models/TradeBatch.cs` (existing) |
| Lookup DTO | `EtfSA.Trades.Models/Queries/TradeBatchLookup.cs` (existing) |
| Criteria class | `EtfSA.Trades.Models/Queries/TradeBatchCriteria.cs` (existing) |
| DbContext configuration | `EtfSA.Trades.Models/TradesDbContext.cs` (existing) |
| Roles definition | `EtfSA.Investors.App/InvestorsRoles.cs` |
| Service interfaces | `EtfSA.Investors.Contracts/Services/IInvestorCommandService.cs` |
| Service implementations | `EtfSA.Investors.App/Services/InvestorCommandService.cs` |
| Controller pattern | `EtfSA.Investors.Api/Controllers/InvestorCommandController.cs` |
| Startup registration | `EtfSA.Maintenance.App/StartupExtensions.cs` |

## Coding Standards Checklist

- [ ] Import ordering: `System.*` → `Microsoft.*` → `EtfSA.*`
- [ ] Namespace-scoped usings (namespace before usings)
- [ ] 2-space indentation, 100-char column limit
- [ ] `[JsonIgnore]` on all navigation properties and audit fields
- [ ] `[Column(TypeName = "datetime2")]` on all DateTime properties
- [ ] `[MaxLength(n)]` on all string properties
- [ ] `/// <summary>` XML doc comments on all public members
- [ ] Block-body methods only (no expression-body on methods)
- [ ] `AsNoTracking()` on all read-only queries
- [ ] Save methods return `null` on delete
- [ ] Primary constructors with explicit field assignment + `/// <param>` docs

## Deferred to Later Phases

| Feature | Deferred To | Reason |
|---|---|---|
| Cart → TradeBatch conversion | Phase 4 (Integrations) | Needs FICA validation, instrument tradeability check via Global API |
| Trade submission to TAU | Phase 5 (Background Services) | Scheduler job: SubmitTradesToGlobal |
| Trade status polling (self_link) | Phase 5 (Background Services) | Scheduler job: TradeRequestScheduleProgram |
| Tax-free limit validation | Phase 4 (Integrations) | Needs GlobalAPI.Contributions |
| Balance check / 90% threshold | Phase 4 (Integrations) | Needs GlobalAPI instrument balance |
| Bank account change processing | Phase 5 (Background Services) | Scheduler: ProcessBankAccountChanges |

## Verification

1. `dotnet build` the full solution — 0 errors, 0 warnings
2. Confirm all 4 new models have correct FK references to Maintenance/Investors
3. Confirm TradesDbContext has 6 DbSets with proper relationship configuration
4. Confirm all controller endpoints return correct types and have `[RequireRole]`
5. Confirm no placeholder `Class1.cs` files remain

## Summary

| Sub-Phase | Work | New Files | Modified Files |
|---|---|---|---|
| 3a | 4 new models + DbContext update | 4 | 2 (DbContext + TradeBatch JsonIgnore fix) |
| 3b | 5 lookups + 1 criteria | 6 | 0 |
| 3c | TradesRoles | 1 | 0 |
| 3d | 2 service interfaces | 2 | 0 |
| 3e | 2 service implementations | 2 | 0 |
| 3f | 2 controllers + StartupExtensions + delete 4 placeholders | 3 | -4 (delete) |


---

### Phase 4: Integrations - Third-party API wrappers -- DONE
**Why fourth:** Critical for trade execution and investor onboarding but can be built once Trades/Investors models exist.

**Completed:** commits `b5fef5086` (feat) + `ea6431193` (HTTP client infrastructure)

**Work completed:**
- Added 6 models: HyphenVerification, TauApiLog, KycddVerification, KycddVerificationResult, HyphenApiLog, KycddApiLog
- Built IntegrationsDbContext with all 6 DbSets
- Created service interfaces: ITauApiClient, IHyphenClient, IKycddClient
- Built service implementations with HttpClient wrappers
- Created StartupExtensions for DI registration (DbContext, HttpClients, services, config)
- Configuration POCOs: TauApiSettings, HyphenApiSettings, KycddApiSettings
- DTOs: HyphenVerificationRequest/Result, TauApi DTOs, KycddVerificationRequest/Result

**Tables covered:** +6 tables (total ~78)

---

### Phase 5: Background Services - Scheduled job implementations -- IN PROGRESS
**Why fifth:** Depends on all App layers being complete.

**Phase 5a — Infrastructure** -- DONE
- Added 5 models to Core.Models: ServerProgram, ServerProgramJob, ServerProgramLog, SystemSetting, SystemSettingValue
- Created BackgroundServicesDbContext (5 DbSets, table mappings, cascade relationships, indexes)
- Created ScheduledProgramBase abstract class (DB-driven intervals, scoped DI per cycle, WriteLogAsync, GetLastRunDateAsync/MarkJobCompleteAsync, exception handling, inactive sleep)
- Created SmtpSettings configuration POCO
- Modified csproj: added Microsoft.EntityFrameworkCore.SqlServer, Security.Models, Integrations.App references
- Build: 0 errors, 0 warnings

**Tables covered:** +5 tables (total ~82)

#### Program Dependency Map

| # | Program | ServerProgramID | Phase 4 Dep | Phase 5 Action |
|---|---------|-----------------|-------------|----------------|
| 1 | SystemProgram | 1 | None | **Full implementation** |
| 2 | EmailScheduledProgram | 2 | None | **Full implementation** |
| 3 | GlobalScheduleProgram | 3 | Critical | Stub with TODO |
| 4 | SMSScheduledProgram | 4 | None (but no SMS model) | **Deferred to Phase 6** |
| 5 | HyphenScheduleProgram | 5 | Partial (IHyphenClient) | **Full implementation** |
| 6 | StatementScheduleProgram | 6 | Yes | Stub with TODO |
| 7 | TAUSynchronisationScheduleProgram | 7 | Critical | Stub with TODO |
| 8 | TradeRequestScheduleProgram | 8 | Yes | Stub with TODO |
| 9 | CheckQueryScheduleProgram | 9 | None | Stub (Singular framework dependency) |
| 10 | InvestorDocumentImporter | 10 | Partial (TAU DB) | Stub with TODO |
| 11 | RecurringTradeRequestDiscrepancyChecker | 11 | Yes | Stub with TODO |

#### Phase 5b — SystemScheduledProgram (ServerProgramID=1)

**New file: `EtfSA.BackgroundServices/Programs/SystemScheduledProgram.cs`**

Migrates `SystemProgram.vb`. Simple heartbeat + calls `[cmdProcs].[cmdClearOldLogs]` stored procedure.

- `ServerProgramId => 1`
- `ProgramName => "System"`
- `DefaultIntervalMs => 300000` (5 minutes)
- `ExecuteScheduledWorkAsync`: writes heartbeat log, executes `Database.ExecuteSqlRawAsync("[cmdProcs].[cmdClearOldLogs]")`

| Action | Path |
|--------|------|
| New | `EtfSA.BackgroundServices/Programs/SystemScheduledProgram.cs` |

#### Phase 5c — EmailScheduledProgram (ServerProgramID=2)

**New file: `EtfSA.BackgroundServices/Programs/EmailScheduledProgram.cs`**

Migrates `EmailScheduledProgram.vb`. Processes the email queue from `SecurityDbContext.Emails`.

- `ServerProgramId => 2`
- `ProgramName => "Email"`
- `DefaultIntervalMs => 30000` (30 seconds)
- `ExecuteScheduledWorkAsync`:
  1. Query `SecurityDbContext.Emails.Where(e => e.SentDate == null).OrderBy(e => e.CreatedDate).Take(50)`
  2. Create `SmtpClient` from `IOptions<SmtpSettings>`
  3. For each email: build `MailMessage` (HTML body), send via SMTP, set `SentDate = DateTime.UtcNow`
  4. `SaveChangesAsync` to persist `SentDate` updates
  5. Log sent count

| Action | Path |
|--------|------|
| New | `EtfSA.BackgroundServices/Programs/EmailScheduledProgram.cs` |

#### Phase 5d — CheckQueryScheduledProgram (ServerProgramID=9)

**New file: `EtfSA.BackgroundServices/Programs/CheckQueryScheduledProgram.cs`**

Stub. The VB code uses `Singular.CheckQueries.CheckQueryList` which is a framework feature. The exact DB schema for check queries needs investigation. Creates the proper class structure with TODO body.

- `ServerProgramId => 9`
- `ProgramName => "Check Query"`
- `DefaultIntervalMs => 3600000` (1 hour)
- Body: TODO stub with documented VB logic (get queries → run each → email failures)

| Action | Path |
|--------|------|
| New | `EtfSA.BackgroundServices/Programs/CheckQueryScheduledProgram.cs` |

#### Phase 5e — HyphenScheduledProgram (ServerProgramID=5)

**New file: `EtfSA.BackgroundServices/Programs/HyphenScheduledProgram.cs`**

Migrates `HyphenScheduleProgram.vb`. Implementable because `IHyphenClient` (from Phase 4 Integrations.Contracts) provides `SubmitVerificationAsync` and `QueryVerificationAsync`.

- `ServerProgramId => 5`
- `ProgramName => "Hyphen"`
- `DefaultIntervalMs => 300000` (5 minutes)
- `ExecuteScheduledWorkAsync`:
  1. **Submit pending**: Query `IntegrationsDbContext.HyphenVerifications.Where(v => v.RequestSentDateTime == null)`, build `HyphenVerificationRequest` from entity properties, call `IHyphenClient.SubmitVerificationAsync`, save `RequestSentDateTime` + `HyphenReference`
  2. **Query pending responses**: Query `.Where(v => v.RequestSentDateTime != null && v.ResponseDateTime == null)`, call `IHyphenClient.QueryVerificationAsync(reference)`, map result fields (AccountExists, AccountIdMatch, InitialsMatch, SurnameNameMatch, AccountOpen, AccountAcceptsCredits, AccountAcceptsDebits, AccountOpenGreaterThreeMonths, IsCellphoneNoValid, IsEmailAddressValid, ResultCode, ResultMessage), save `ResponseDateTime`

| Action | Path |
|--------|------|
| New | `EtfSA.BackgroundServices/Programs/HyphenScheduledProgram.cs` |

#### Phase 5f — Program.cs wiring + BackgroundCurrentUserService + cleanup

**New file: `EtfSA.BackgroundServices/Infrastructure/BackgroundCurrentUserService.cs`**

Since BackgroundServices is a Worker Service (no HTTP context), `ICurrentUserService` needs a no-op implementation:
- `GetCurrentUserId()` → `1` (system user)
- `GetCurrentUserName()` → `"SYSTEM"`
- `HasRole(role)` → `true`

**Modify: `EtfSA.BackgroundServices/Program.cs`**
- Register `BackgroundServicesDbContext` with SQL Server
- Register `SecurityDbContext` with SQL Server (for email queue)
- Register `ICurrentUserService` → `BackgroundCurrentUserService` (Singleton)
- Register `AddIntegrationsServices(builder.Configuration)` (for Hyphen client DI)
- Configure `SmtpSettings` from `"Smtp"` section
- Register active hosted services: `SystemScheduledProgram`, `EmailScheduledProgram`, `CheckQueryScheduledProgram`, `HyphenScheduledProgram`
- Comment out Phase 4-dependent services (with clear labels)

**Modify: `EtfSA.BackgroundServices/appsettings.json`**
- Add `ConnectionStrings.DefaultConnection`
- Add `Smtp` section (Host, Port, Username, Password, FromAddress, FromName, EnableSsl)
- Add `HyphenApi` section (BaseUrl, AccessKey, SecretKey)
- Add `TauApi` section (BaseUrl, EnableLogging)

**Delete: `EtfSA.BackgroundServices/Worker.cs`** — placeholder no longer needed

| Action | Path |
|--------|------|
| New | `EtfSA.BackgroundServices/Infrastructure/BackgroundCurrentUserService.cs` |
| Modify | `EtfSA.BackgroundServices/Program.cs` |
| Modify | `EtfSA.BackgroundServices/appsettings.json` |
| Delete | `EtfSA.BackgroundServices/Worker.cs` |

#### Phase 5g — TAU-dependent program stubs (ServerProgramIDs 3, 6, 7, 8, 10, 11)

Create properly structured stubs for all Phase 4-dependent programs. Each extends `ScheduledProgramBase` with correct `ServerProgramId`, `ProgramName`, and `DefaultIntervalMs`, but with a TODO body documenting the exact VB logic to migrate.

**6 new files in `EtfSA.BackgroundServices/Programs/`:**

1. **GlobalScheduledProgram.cs** (ID=3, "Global Trade Submission", 300000ms)
   - TODO: Calls `SchedulerTradeRequest.SubmitTradesToGlobal()` which orchestrates:
     - `SubmitPurchases` — POST lump-sum contributions via TAU API
     - `SubmitSales` — POST withdrawals with instrument-specific logic
     - `SubmitSwitches` — POST switches between instruments
     - `SubmitRecurringContributions` — POST recurring contributions with contract/bank verification
   - Depends on: `ITauApiClient` trade submission methods (Phase 4 Part 2)

2. **TauSynchronisationScheduledProgram.cs** (ID=7, "TAU Synchronisation", 3600000ms)
   - TODO: 4 sub-jobs using `GetLastRunDateAsync`/`MarkJobCompleteAsync`:
     - `SyncPrices` — GET instruments from TAU, update `Instrument.SellPrice`/`BuyPrice`
     - `SyncInvestorDetails` — PUT/POST investor data to TAU (incremental since last run)
     - `UpdateFeeConfigurations` — POST fee configs per investor-portfolio contract
     - `SyncModelPortfolios` — GET model portfolio compositions from TAU
   - Depends on: `ITauApiClient` Person/Contract/Instrument methods (Phase 4 Part 2)

3. **TradeRequestScheduledProgram.cs** (ID=8, "Trade Request Status", 300000ms)
   - TODO: Poll pending trades with `SelfLink != null`, check status via TAU Contributions endpoint, update trade status (Done/Failed/Cancelled)
   - Depends on: `ITauApiClient` Contributions.PendingDirectDebitTradeDone (Phase 4 Part 2)

4. **StatementScheduledProgram.cs** (ID=6, "Statement Generation", 86400000ms)
   - TODO: Generate statement emails by retrieving PDFs from TAU Statement API and queueing emails
   - Depends on: `ITauApiClient` Statement methods (Phase 4 Part 2)

5. **InvestorDocumentImporterProgram.cs** (ID=10, "Investor Document Import", 3600000ms)
   - TODO: Scan filesystem for PDFs, extract contract number from filename, look up investor via TAU DB, store document + create InvestorDocument record, archive processed file
   - Depends on: TAU DB connection, document storage (replacing Singular.Documents)

6. **RecurringTradeRequestDiscrepancyProgram.cs** (ID=11, "Recurring Trade Discrepancy", 86400000ms)
   - TODO: Compare Hub RecurringTradeRequests against TAU active recurring trades, generate Excel report (ClosedXML), email to admin
   - Depends on: TAU DB connection, `ITauApiClient`, Excel generation library

All stubs registered in `Program.cs` with commented-out `AddHostedService<T>()` lines.

| Action | Path |
|--------|------|
| New | `EtfSA.BackgroundServices/Programs/GlobalScheduledProgram.cs` |
| New | `EtfSA.BackgroundServices/Programs/TauSynchronisationScheduledProgram.cs` |
| New | `EtfSA.BackgroundServices/Programs/TradeRequestScheduledProgram.cs` |
| New | `EtfSA.BackgroundServices/Programs/StatementScheduledProgram.cs` |
| New | `EtfSA.BackgroundServices/Programs/InvestorDocumentImporterProgram.cs` |
| New | `EtfSA.BackgroundServices/Programs/RecurringTradeRequestDiscrepancyProgram.cs` |

#### Phase 5h — Coding standards cleanup + Neo analyzer pass

Apply the same standards checklist used in Phases 1-3:
- Import ordering: `System.*` → `Microsoft.*` → `EtfSA.*`
- Namespace-scoped usings
- `[Column(TypeName = "datetime2")]` on all DateTime properties
- `[MaxLength(n)]` on all string properties
- `/// <summary>` XML doc comments on all public members
- Block-body methods
- `.ConfigureAwait(false)` on all async calls
- `AsNoTracking()` on read-only queries
- Fix any Neo analyzer warnings (NEO2200, NEO1717, NEO0023, etc.)

#### Phase 5 — Deferred

| Feature | Deferred To | Reason |
|---|---|---|
| GlobalScheduleProgram body | Phase 4 Part 2 complete | Needs ITauApiClient trade submission |
| TAUSynchronisationScheduleProgram body | Phase 4 Part 2 complete | Needs ITauApiClient Person/Contract/Instrument |
| TradeRequestScheduleProgram body | Phase 4 Part 2 complete | Needs ITauApiClient Contributions |
| StatementScheduleProgram body | Phase 4 Part 2 complete | Needs ITauApiClient Statement |
| InvestorDocumentImporter body | Phase 4 + document storage | Needs TAU DB + Singular.Documents replacement |
| RecurringTradeRequestDiscrepancyChecker body | Phase 4 + Excel library | Needs TAU DB + ITauApiClient + ClosedXML |
| SMSScheduledProgram | Phase 6 | No SMS model in C# yet |

#### Phase 5 — Key Patterns

| Pattern | Reference File |
|---|---|
| Entity model | `EtfSA.Trades.Models/Models/TradeBatch.cs` |
| DbContext | `EtfSA.Trades.Models/TradesDbContext.cs` |
| BackgroundService | `EtfSA.BackgroundServices/Infrastructure/ScheduledProgramBase.cs` |
| Startup registration | `EtfSA.Integrations.App/StartupExtensions.cs` |
| Email model (queue) | `EtfSA.Security.Models/Models/Email.cs` |
| Cross-context DbContext | `EtfSA.Security.Models/SecurityDbContext.cs` |
| IHyphenClient | `EtfSA.Integrations.Contracts/Services/IHyphenClient.cs` |
| HyphenVerification entity | `EtfSA.Integrations.Models/Models/HyphenVerification.cs` |

#### Phase 5 — Implementation Order

1. **5a** — Infrastructure (models, DbContext, base class, config) — DONE
2. **5f** — Program.cs + BackgroundCurrentUserService — verify DI wiring compiles
3. **5b** — SystemScheduledProgram — simplest program, validates base class works
4. **5c** — EmailScheduledProgram — validates cross-context SecurityDbContext access
5. **5e** — HyphenScheduledProgram — validates Integrations context access
6. **5d** — CheckQueryScheduledProgram — stub
7. **5g** — All TAU-dependent stubs — can be done in any order
8. **5h** — Coding standards cleanup

---

### Phase 6: Security - Add missing child models
**Why sixth:** Low priority additions to already-complete context.

**Work required:**
- Add models: EmailAttachment, ExternalRegistrationDetail
- Add SMS models: Sms, SmsRecipient (could be separate Communications context or part of Security)
- ExternalMarketing model

**Tables covered:** +5 tables (total ~92)

---

### Phase 7: Reporting - Dynamic reports and logging
**Why last:** No other contexts depend on it. Operational/administrative functionality.

**Work required:**
- Add models: DynamicReport, DynamicReportGroup, DynamicReportParameter
- Add log models: WebError, GlobalAPILog (if not in Integrations), ThisIsMeAPILog
- Build report execution engine (replaces Crystal Reports ET.Reports project)
- Implement `rpt*` stored procedures as query services

**Tables covered:** +6 tables (total ~98)

---

### Tables intentionally skipped (~7)
| Table | Reason |
|---|---|
| AuditTrails/Details/Tables/Users/Lookups (5) | Replaced by BaseDbContext built-in audit trail |
| WebGridInfo / WebGridUserInfo (2) | Replaced by React frontend state |
| sysdiagrams | SQL Server metadata, not application data |
| DDLEvents | Database DDL auditing, not application concern |
| Imports | One-time data import tracking |

---

## Summary

| Phase | Context | Work Type | New Models | Cumulative Tables | Status |
|---|---|---|---|---|---|
| 1a | Maintenance | 7 new models + DbContext | 7 | 39 | DONE |
| 1b | Maintenance | 18 new lookup DTOs | — | 39 | DONE |
| 1c | Maintenance | Role enums for all entities | — | 39 | DONE |
| 1d | Maintenance | Complete service CRUD methods | — | 39 | DONE |
| 1e | Maintenance | Complete controller endpoints | — | 39 | DONE |
| 1f | Maintenance | Refactor to coding standards | — | 39 | DONE |
| 2a | Investors | 6 new models + DbContext (5 tables don't exist) | 6 | 67 | DONE |
| 2b | Investors | 4 lookup DTOs + 2 criteria classes | — | 67 | DONE |
| 2c | Investors | 4 role enum groups (ForeignTax, History, Links, StatusHistory) | — | 67 | DONE |
| 2d | Investors | 9 new service methods (5 query, 4 command) | — | 67 | DONE |
| 2e | Investors | 12 controller endpoints (6 query, 6 command) | — | 67 | DONE |
| 2f | Investors | 3 business logic SPs migrated to EF Core LINQ | — | 67 | DONE |
| 2g | Investors | Code standards refactoring (6 entity files + query service) | — | 67 | DONE |
| 2h | Investors | Neo analyzer warning cleanup (NEO2200 × 14, NEO1717/1724, NEO0023, NEO0016) | — | 67 | DONE |
| 3 | Trades | Full context build (6 entities, CRUD, controllers) | 4 | 72 | DONE |
| 4 | Integrations | API wrapper services + 6 models (TAU, Hyphen, KYCDD) | 6 | 78 | DONE |
| 5a | Background Services | Infrastructure: 5 models, DbContext, ScheduledProgramBase, SmtpSettings, csproj | 5 | 82 | DONE |
| 5b | Background Services | SystemScheduledProgram (heartbeat + clear logs) | — | 82 | TODO |
| 5c | Background Services | EmailScheduledProgram (email queue processing) | — | 82 | TODO |
| 5d | Background Services | CheckQueryScheduledProgram (stub) | — | 82 | TODO |
| 5e | Background Services | HyphenScheduledProgram (submit/query verifications) | — | 82 | TODO |
| 5f | Background Services | Program.cs wiring + BackgroundCurrentUserService + cleanup | — | 82 | TODO |
| 5g | Background Services | 6 TAU-dependent program stubs | — | 82 | TODO |
| 5h | Background Services | Coding standards cleanup + Neo analyzer pass | — | 82 | TODO |
| 6 | Security | Missing child models | 5 | 87 | TODO |
| 7 | Reporting | Full context build | 6 | 93 | TODO |
