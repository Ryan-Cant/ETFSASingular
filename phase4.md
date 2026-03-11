# Phase 4: Integrations — Models + HTTP Client Infrastructure

## Context

Phases 1-3 are complete (72 of 105 tables modeled). Phase 4 builds the Integrations bounded context, which wraps external APIs (TAU Global API, Hyphen bank verification, KYCDD). Unlike Phases 1-3 (CRUD entity migration), Phase 4 introduces HTTP client infrastructure for third-party integrations.

**Scope decision**: Models + Infrastructure first. Full API wrapper business logic (tax-free validation, contract creation orchestration, etc.) deferred to a later sub-phase.

**Placement decision**: PoliticalSensitivity goes in Investors context (child of Investor with InvestorID FK), not Integrations.

**OTPType**: Already handled as `OtpType` enum in `EtfSA.Security.Models.Enums.OtpType` — skip.

---

## Sub-Phases

### Phase 4a — Add 3 new entity models + update DbContexts

**New model in `EtfSA.Investors.Models/Models/`:**

1. **PoliticalSensitivity.cs** — from `PoliticalSensitivity.vb`
   - PK: `PoliticalSensitivityId` (int)
   - FK: `InvestorId` (int, → Investor)
   - Properties: `AssociatedInd` (bool), `Jurisdiction` (string? MaxLength 50), `Duration` (string? MaxLength 50), `Year` (string?), `Position` (string? MaxLength 50)
   - Implements: `IAuditTrailEntity` (CreatedBy, CreatedDateTime)
   - No navigation collection needed on Investor (standalone child)

**New models in `EtfSA.Integrations.Models/Models/`:**

2. **HyphenVerification.cs** — from `HyphenVerification.vb`
   - PK: `HyphenVerificationId` (int)
   - FK: `InvestorBankDetailId` (int?, cross-context to Investors)
   - Properties: `AccountHolderRelationship` (string? MaxLength 20), `Bank` (string? MaxLength 50), `BranchCode` (string? MaxLength 50), `AccountType` (string? MaxLength 50), `AccountNumber` (string? MaxLength 30), `BankAccountName` (string? MaxLength 100), `FirstName` (string? MaxLength 15), `Surname` (string? MaxLength 30), `MaidenSurname` (string? MaxLength 30), `IdNo` (string? MaxLength 15), `RequestSentDateTime` (DateTime?), `HyphenReference` (string? MaxLength 20), `ResponseDateTime` (DateTime?), `AccountExists` (bool?), `AccountIdMatch` (bool?), `InitialsMatch` (bool?), `SurnameNameMatch` (bool?), `AccountOpen` (bool?), `AccountAcceptsCredits` (bool?), `AccountAcceptsDebits` (bool?), `AccountOpenGreaterThreeMonths` (bool?), `ResultCode` (string? MaxLength 10), `ResultMessage` (string? MaxLength 200), `CellphoneNo` (string?), `EmailAddress` (string?), `IsCellphoneNoValid` (bool?), `IsEmailAddressValid` (bool?)
   - Implements: `ITemporalEntity`

3. **GlobalApiLog.cs** — from `cmdLogJsonResponse` SP
   - PK: `GlobalApiLogId` (int)
   - Properties: `Address` (string? MaxLength 500), `InputJson` (string?), `OutputJson` (string?), `CreatedBy` (int?), `CreatedDateTime` (DateTime)
   - No interfaces (simple log table)

**DbContext updates:**
- `InvestorsDbContext.cs`: Add `PoliticalSensitivities` DbSet, `ToTable("PoliticalSensitivities")`, configure 1:N relationship Investor → PoliticalSensitivity (cascade delete)
- `IntegrationsDbContext.cs` (new, replaces Class1.cs): Add `HyphenVerifications` and `GlobalApiLogs` DbSets with table mappings

**Files to create:**
- `EtfSA.Investors.Models/Models/PoliticalSensitivity.cs`
- `EtfSA.Integrations.Models/Models/HyphenVerification.cs`
- `EtfSA.Integrations.Models/Models/GlobalApiLog.cs`
- `EtfSA.Integrations.Models/IntegrationsDbContext.cs`

**Files to modify:**
- `EtfSA.Investors.Models/InvestorsDbContext.cs` (add PoliticalSensitivity DbSet + relationship)

**Pattern references:**
- Entity model: `EtfSA.Trades.Models/Models/TradeBatch.cs`
- DbContext: `EtfSA.Trades.Models/TradesDbContext.cs`

---

### Phase 4b — Add lookup DTOs and criteria classes

**New in `EtfSA.Investors.Models/Queries/`:**

1. **PoliticalSensitivityLookup.cs**
   - Properties: PoliticalSensitivityId, InvestorId, AssociatedInd, Jurisdiction, Duration, Year, Position

**New in `EtfSA.Integrations.Models/Queries/`:**

2. **HyphenVerificationLookup.cs**
   - Properties: HyphenVerificationId, InvestorBankDetailId, Bank, BranchCode, AccountType, AccountNumber, BankAccountName, FirstName, Surname, IdNo, RequestSentDateTime, HyphenReference, ResponseDateTime, AccountExists, AccountIdMatch, InitialsMatch, SurnameNameMatch, AccountOpen, AccountAcceptsCredits, AccountAcceptsDebits, AccountOpenGreaterThreeMonths, ResultCode, ResultMessage, IsCellphoneNoValid, IsEmailAddressValid

3. **HyphenVerificationCriteria.cs**
   - Filters: InvestorBankDetailId, RequestSent (bool? — RequestSentDateTime != null), ResponseReceived (bool? — ResponseDateTime != null)

4. **GlobalApiLogLookup.cs**
   - Properties: GlobalApiLogId, Address, InputJson (truncated?), OutputJson (truncated?), CreatedBy, CreatedDateTime

**Pattern references:**
- Lookup: `EtfSA.Trades.Models/Queries/TradeBatchLookup.cs`
- Criteria: `EtfSA.Trades.Models/Queries/TradeBatchCriteria.cs`

---

### Phase 4c — Expand roles

**Modify `EtfSA.Investors.App/InvestorsRoles.cs`:**
- Add `PoliticalSensitivities` group: View, Edit, Delete

**New `EtfSA.Integrations.App/IntegrationsRoles.cs`:**
- `HyphenVerifications`: View, Edit, Delete
- `GlobalApiLogs`: View (read-only log data)

**Pattern reference:** `EtfSA.Investors.App/InvestorsRoles.cs`

---

### Phase 4d — Build service interfaces (Contracts)

**Extend `EtfSA.Investors.Contracts/Services/IInvestorQueryService.cs`:**
- `GetPoliticalSensitivitiesForInvestorAsync(int investorId)` → `IReadOnlyList<PoliticalSensitivityLookup>`

**Extend `EtfSA.Investors.Contracts/Services/IInvestorCommandService.cs`:**
- `SavePoliticalSensitivityAsync(PoliticalSensitivity)` → `PoliticalSensitivityLookup?`
- `DeletePoliticalSensitivityAsync(int politicalSensitivityId)` → `Task`

**New `EtfSA.Integrations.Contracts/Services/IIntegrationsQueryService.cs`:**
- `GetHyphenVerificationsAsync(HyphenVerificationCriteria)` → `IReadOnlyList<HyphenVerificationLookup>`
- `GetHyphenVerificationsForBankDetailAsync(int investorBankDetailId)` → `IReadOnlyList<HyphenVerificationLookup>`
- `GetGlobalApiLogsPagedAsync(PageRequest)` → `PageResult<GlobalApiLogLookup>`

**New `EtfSA.Integrations.Contracts/Services/IIntegrationsCommandService.cs`:**
- `SaveHyphenVerificationAsync(HyphenVerification)` → `HyphenVerificationLookup?`
- `DeleteHyphenVerificationAsync(int hyphenVerificationId)` → `Task`
- `LogGlobalApiCallAsync(string address, string inputJson, string outputJson)` → `Task`

**Pattern references:**
- `EtfSA.Trades.Contracts/Services/ITradesQueryService.cs`
- `EtfSA.Trades.Contracts/Services/ITradesCommandService.cs`

---

### Phase 4e — Build service implementations (App)

**Extend `EtfSA.Investors.App/Services/InvestorQueryService.cs`:**
- Implement `GetPoliticalSensitivitiesForInvestorAsync` using `AsNoTracking().Select()` projection

**Extend `EtfSA.Investors.App/Services/InvestorCommandService.cs`:**
- Implement `SavePoliticalSensitivityAsync` / `DeletePoliticalSensitivityAsync`

**New `EtfSA.Integrations.App/Services/IntegrationsQueryService.cs`:**
- Primary constructor with `IntegrationsDbContext`
- All queries use `AsNoTracking()`

**New `EtfSA.Integrations.App/Services/IntegrationsCommandService.cs`:**
- Primary constructor with `IntegrationsDbContext`
- Standard `ApplyChanges`/`SaveChangesAsync` pattern

**Pattern references:**
- `EtfSA.Trades.App/Services/TradesQueryService.cs`
- `EtfSA.Trades.App/Services/TradesCommandService.cs`

---

### Phase 4f — Add controller endpoints

**Extend `EtfSA.Investors.Api/Controllers/InvestorQueryController.cs`:**
- `GET /api/investors/{investorId}/political-sensitivities` → list

**Extend `EtfSA.Investors.Api/Controllers/InvestorCommandController.cs`:**
- `POST /api/investors/political-sensitivity` → save
- `DELETE /api/investors/political-sensitivity/{politicalSensitivityId}` → delete

**New `EtfSA.Integrations.Api/Controllers/IntegrationsQueryController.cs`:**
- `GET /api/integrations/hyphen-verification/by-bank-detail/{investorBankDetailId}` → list
- `POST /api/integrations/hyphen-verification/search` → filtered list
- `POST /api/integrations/global-api-log/lookup/paged` → paged

**New `EtfSA.Integrations.Api/Controllers/IntegrationsCommandController.cs`:**
- `POST /api/integrations/hyphen-verification` → save
- `DELETE /api/integrations/hyphen-verification/{hyphenVerificationId}` → delete

All endpoints with `[RequireRole]` attributes.

**Pattern references:**
- `EtfSA.Trades.Api/Controllers/TradesQueryController.cs`
- `EtfSA.Trades.Api/Controllers/TradesCommandController.cs`

---

### Phase 4g — TAU API HttpClient infrastructure

**New `EtfSA.Integrations.Models/Configuration/TauApiSettings.cs`:**
- Properties: `BaseUrl`, `Username`, `Password`, `IFAName`, `AgencyName`, `BrandName`, `FeeSplitName`, `FeeStructureName`, `NormalInvestmentPlanName`, `TaxFreeSavingsPlanName`, `RetirementAnnuityPlanName`, `AutoApprovePerson`, `AutoApproveContract`, `InstrumentLimit`, `PasswordProtectInvestorDocuments`, `EnableLogging`
- Binds to `appsettings.json` section `"TauApi"`

**New `EtfSA.Integrations.Contracts/Services/ITauApiClient.cs`:**
```
Task<string> GetAsync(string path);
Task<T?> GetAsync<T>(string path);
Task<byte[]> GetBytesAsync(string path);
Task<string> PostAsync(string path, object? body = null);
Task<T?> PostAsync<T>(string path, object? body = null);
```

**New `EtfSA.Integrations.App/Services/TauApiClient.cs`:**
- Primary constructor with `HttpClient` (via `IHttpClientFactory`), `IOptions<TauApiSettings>`, `IIntegrationsCommandService` (for logging)
- Basic auth header from settings
- JSON serialization with `System.Text.Json`
- Error handling: catch `HttpRequestException`, log via `LogGlobalApiCallAsync`
- Response stream reading, JSON deserialization

**New `EtfSA.Integrations.Models/Configuration/HyphenApiSettings.cs`:**
- Properties: `BaseUrl` (default `https://api.hyphen.co.za`), `AccessKey`, `SecretKey`
- Binds to `"HyphenApi"` section

**New `EtfSA.Integrations.Contracts/Services/IHyphenClient.cs`:**
```
Task<HyphenVerificationResult> SubmitVerificationAsync(HyphenVerificationRequest request);
Task<HyphenVerificationResult?> QueryVerificationAsync(string transactionReference);
```

**New `EtfSA.Integrations.App/Services/HyphenClient.cs`:**
- HttpClient with HMAC-SHA256 token generation (from VB `SetRequestAuthorisation`)
- Endpoints: `POST /webservice/avs/avsRequest`, `POST /webservice/avs/avsSearch`

**New `EtfSA.Integrations.Models/Configuration/KycddApiSettings.cs`:**
- Properties: `BaseUrl`, `ApiKey`
- Binds to `"KycddApi"` section

**New `EtfSA.Integrations.Contracts/Services/IKycddClient.cs`:**
```
Task<InsertClientResponse> InsertClientAsync(InsertClientRequest request, string workflowId);
Task<ClientUrlResponse> GetClientUrlAsync(ClientUrlRequest request, string workflowId);
Task<ClientDocumentsResponse> GetClientDocumentsAsync(ClientDocumentRequest request);
```

**New `EtfSA.Integrations.App/Services/KycddClient.cs`:**
- HttpClient with API key auth header

**New DTO files in `EtfSA.Integrations.Models/Dtos/`:**
- `Hyphen/HyphenVerificationRequest.cs` — AccountNumber, BranchCode, IdNumber, LastName, PhoneNumber, EmailAddress
- `Hyphen/HyphenVerificationResult.cs` — Success, AccountExists, AccountIdMatch, InitialsMatch, SurnameNameMatch, AccountOpen, AccountAcceptsCredits, AccountAcceptsDebits, AccountOpenGreaterThreeMonths, PhoneValid, EmailValid, TransactionReference, MessageCode, MessageDescription
- `Kycdd/InsertClientRequest.cs`, `InsertClientResponse.cs`
- `Kycdd/ClientUrlRequest.cs`, `ClientUrlResponse.cs`
- `Kycdd/ClientDocumentRequest.cs`, `ClientDocumentsResponse.cs`

---

### Phase 4h — StartupExtensions + Program.cs + cleanup

**New `EtfSA.Integrations.App/StartupExtensions.cs`:**
- `AddIntegrationsServices(IServiceCollection, IConfiguration)`:
  - Register `IntegrationsDbContext` with SQL Server
  - Register `IIntegrationsCommandService` → `IntegrationsCommandService` (Scoped)
  - Register `IIntegrationsQueryService` → `IntegrationsQueryService` (Scoped)
  - Bind `TauApiSettings`, `HyphenApiSettings`, `KycddApiSettings` from configuration
  - Register named `HttpClient` for TAU API (with base address + auth)
  - Register named `HttpClient` for Hyphen API
  - Register named `HttpClient` for KYCDD API
  - Register `ITauApiClient` → `TauApiClient` (Scoped)
  - Register `IHyphenClient` → `HyphenClient` (Scoped)
  - Register `IKycddClient` → `KycddClient` (Scoped)

**Modify `EtfSA.Core.Api/Program.cs`:**
- Add `using EtfSA.Integrations.App;`
- Add `builder.Services.AddIntegrationsServices(builder.Configuration);`

**Update csproj files as needed:**
- `EtfSA.Integrations.Models.csproj`: Add `Investors.Models` reference for cross-context FK awareness
- `EtfSA.Integrations.Contracts.csproj`: Verify references
- `EtfSA.Integrations.App.csproj`: May need `Microsoft.Extensions.Http` for IHttpClientFactory; keep RestSharp or replace (prefer IHttpClientFactory)

**Delete placeholder files:**
- `EtfSA.Integrations.Models/Class1.cs`
- `EtfSA.Integrations.Contracts/Class1.cs`
- `EtfSA.Integrations.App/Class1.cs`
- `EtfSA.Integrations.Api/Class1.cs`

**Pattern reference:** `EtfSA.Trades.App/StartupExtensions.cs`

---

### Phase 4i — Code standards + Neo analyzer cleanup

Apply the same standards checklist used in Phase 3:
- Import ordering: `System.*` → `Microsoft.*` → `EtfSA.*`
- Namespace-scoped usings
- `[JsonIgnore]` on navigation properties
- `[Column(TypeName = "datetime2")]` on DateTime properties
- `[MaxLength(n)]` on string properties
- `/// <summary>` XML doc comments on all public members
- Block-body methods, `AsNoTracking()` on reads
- Primary constructors with `/// <param>` docs
- Fix any Neo analyzer warnings

---

## Key Patterns to Follow

| Pattern | Reference File |
|---|---|
| Entity model | `EtfSA.Trades.Models/Models/TradeBatch.cs` |
| DbContext | `EtfSA.Trades.Models/TradesDbContext.cs` |
| Lookup DTO | `EtfSA.Trades.Models/Queries/TradeBatchLookup.cs` |
| Criteria class | `EtfSA.Trades.Models/Queries/TradeBatchCriteria.cs` |
| Roles definition | `EtfSA.Investors.App/InvestorsRoles.cs` |
| Service interfaces | `EtfSA.Investors.Contracts/Services/IInvestorCommandService.cs` |
| Service implementations | `EtfSA.Investors.App/Services/InvestorCommandService.cs` |
| Controller pattern | `EtfSA.Trades.Api/Controllers/TradesQueryController.cs` |
| Startup registration | `EtfSA.Trades.App/StartupExtensions.cs` |

## Deferred to Later Sub-Phase (Phase 4 Part 2)

| Feature | Reason |
|---|---|
| TAU Person service (PostPerson, PutPersons, GetInvestorOID) | Complex orchestration logic |
| TAU Contract service (PostContract, CheckContract, GetContractBalances) | Multi-step workflow |
| TAU Contributions service (PostLumpSum, tax-free validation) | Depends on Contract service |
| TAU Instrument service (GetInstruments, price sync) | Background service dependency |
| TAU Statement service (GetDetailedStatement, GetSummaryStatement) | Byte array response handling |
| TAU Withdrawals service (PostWithdrawal, PostRecurringWithdrawal) | Complex nested JSON models |
| TAU Banks service (GetBankAccountOID, PostBankAccount) | Depends on Contract service |
| TAU Switch service (PostSwitch) | Complex buy/sell model construction |

## Verification

1. `dotnet build` the full solution — 0 errors, 0 warnings
2. Confirm HyphenVerification and GlobalApiLog models in IntegrationsDbContext
3. Confirm PoliticalSensitivity model in InvestorsDbContext with Investor FK
4. Confirm all controller endpoints return correct types and have `[RequireRole]`
5. Confirm TAU, Hyphen, and KYCDD HttpClient services resolve from DI
6. Confirm no placeholder `Class1.cs` files remain in Integrations projects
7. Confirm IntegrationsServices registered in `Program.cs`

## Summary

| Sub-Phase | Work | New Files | Modified Files |
|---|---|---|---|
| 4a | 3 models + DbContext | 4 (PoliticalSensitivity, HyphenVerification, GlobalApiLog, IntegrationsDbContext) | 1 (InvestorsDbContext) |
| 4b | 3 lookups + 1 criteria | 4 | 0 |
| 4c | Roles | 1 (IntegrationsRoles) | 1 (InvestorsRoles) |
| 4d | Service interfaces | 2 (IIntegrationsQuery, IIntegrationsCommand) | 2 (IInvestorQuery, IInvestorCommand) |
| 4e | Service implementations | 2 (IntegrationsQuery, IntegrationsCommand) | 2 (InvestorQuery, InvestorCommand) |
| 4f | Controllers | 2 (IntegrationsQuery, IntegrationsCommand) | 2 (InvestorQuery, InvestorCommand) |
| 4g | HTTP client infra | ~14 (3 settings, 3 client interfaces, 3 client impls, ~5 DTO files) | 0 |
| 4h | Startup + cleanup | 1 (StartupExtensions) | 1 (Program.cs) + delete 4 placeholders |
| 4i | Code standards | 0 | As needed |
