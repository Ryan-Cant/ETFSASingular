# C# API Layer Code Review

Reviewing against `.github/backend-instructions.md` and `.github/copilot-instructions.md`.

## Phases

| Phase | Module(s) | Status |
|-------|-----------|--------|
| 1 | Security | ✅ Complete |
| 2 | Core | ✅ Complete |
| 3 | Investors | ✅ Complete |
| 4 | Maintenance | ✅ Complete |
| 5 | Trades | ✅ Complete |
| 6 | Reporting + Integrations + Notifications + BackgroundServices | ✅ Complete |

---

## Phase 1 — Security Module

### Critical / High

| # | File | Issue |
|---|------|-------|
| 1 | Controllers | CQRS: no Query/Command split — controllers mix reads and writes |
| 2 | PasswordService.cs:112 | `ChangePasswordAsync` returns `string` not `ApiResponse` |
| 3 | PasswordService.cs:77,119 | Directly calls `RegistrationService.ValidatePasswordPolicy` — cross-service coupling |
| 4 | OtpService.cs:67 | `FailedOtpCount` not reset on OTP resend — users permanently locked after 5 failures |

### Medium

| # | File | Issue |
|---|------|-------|
| 5 | OtpService.cs + RegistrationService.cs | `GenerateOtp()` duplicated — move to shared utility |
| 6 | AuthenticationService.cs:70,97 | Magic strings: `"Web"` and `"Administrator"` — extract to consts |
| 7 | AuthenticationService.cs:100,156 | `fullName` construction logic duplicated — extract to private method |
| 8 | UserManagementService.cs | Inconsistent `this.` prefix (other services all use `this.dbContext`) |
| 9 | JwtTokenService / PasswordService / RegistrationService | Raw `IConfiguration` instead of Options Pattern |
| 10 | JwtTokenService.cs:60 | `new JwtSecurityTokenHandler()` allocated per token — use static readonly |

### Low / Style

| # | File | Issue |
|---|------|-------|
| 11 | All files | Missing XML documentation (required by `GenerateDocumentationFile`) |
| 12 | Controllers | Inconsistent `ConfigureAwait(false)` — present in UserManagementController, absent in SecurityController |
| 13 | PasswordHasher.cs:39 | SHA1 legacy path has no comment explaining intentional backward-compat usage |
| 14 | SecurityController.cs:42 | Route param named `queryString` should be `token` |

---

## Phase 2 — Core Module

### Critical / High

| # | File | Issue | Status |
|---|------|-------|--------|
| 1 | ServiceScheduleController.cs | Directly queries `BackgroundServicesDbContext` — no service layer; no class-level `[Authorize]` | ✅ Fixed |
| 2 | SystemSettingsController.cs | Mixes reads and writes — no Query/Command split | ✅ Fixed |
| 3 | SystemSettingsCommandService.cs | `SaveCategoryAsync` never deletes removed child values — functional data loss bug | ✅ Fixed |
| 4 | Core.Models + Security.Models | `ApiResponse` duplicated with different shapes (`GUID`/`Guid`, `APIValidationMessageList`/`ApiValidationMessageList`) | ✅ Fixed |
| 5 | DashboardService.cs | Naming violates CQRS — should be `DashboardQueryService` / `IDashboardQueryService` | ✅ Fixed |

### Medium

| # | File | Issue | Status |
|---|------|-------|--------|
| 6 | SystemSettingsController.cs | `SaveCategory` accepts `SystemSetting` EF entity as HTTP body — should be DTO | ✅ Fixed |
| 7 | ServiceScheduleController.cs + SystemSettingsController.cs | `UpdateServerProgramRequest` and `SaveSettingValueRequest` defined inside controller files | ✅ Fixed |
| 8 | ServiceScheduleController.cs | No class-level `[Authorize]` | ✅ Fixed |
| 9 | SystemSettingsQueryService.cs | `GetSettingValueAsync` loads full category to find one value — replace with direct query | ✅ Fixed |
| 10 | QueryableExtensions.cs | `ApplySort` calls `Expression.Property(parameter, sortColumn)` without validating the property exists | ✅ Fixed |
| 11 | DashboardService.cs | Magic number `AddDays(-30)` — extract to named constant | ✅ Fixed |

### Low / Style

| # | File | Issue |
|---|------|-------|
| 12 | DashboardController.cs + IDashboardService.cs | Missing XML docs |
| 13 | Program.cs | `using` imports not alphabetically ordered |
| 14 | Core.Models ApiResponse | 4-space indent; `using` outside namespace; `GUID` (all-caps); `APIValidationMessageList` (wrong casing) |
| 15 | Program.cs | `ValidateOnBuild = false, ValidateScopes = false` disables both DI validations |

---

## Phase 3 — Investors Module

### Critical / High

| # | File | Issue | Status |
|---|------|-------|--------|
| 1 | `InvestorQueryService.cs:129-150` | Missing `AsNoTracking()` on read-only queries (GetBankDetailsForInvestor, GetDocumentsForInvestor) | ✅ Fixed |
| 2 | `InvestorUpdateOrchestrationService.cs:22-23` | Magic numbers: `FicaVerifiedStatusId = 8`, `ReadyToInvestStatusId = 9` — no documentation | ✅ Fixed |
| 3 | `CallCentreCommandService.cs:20-22,146` | Magic status codes (0, 1, 2) and inline `ficaStatusVerified = 2` — promoted to class-level constants with docs | ✅ Fixed |
| 4 | `InvestorDocumentFacadeController.cs:34` | Magic number: inline `taxCertificateDocumentTypeId = 13` — promoted to class-level constant | ✅ Fixed |
| 5 | `DocumentFacadeController.cs:165` | Magic number: `ResponseCache(Duration = 15552000)` — extracted to named constant | ✅ Fixed |

### Low / Style

| # | File | Issue | Status |
|---|------|-------|--------|
| 6 | `Investor.cs` | Missing `[JsonIgnore]` on navigation properties (InvestorType, InvestorStatus, Province, Country, InvestorSource, Portfolios, BankDetails, Documents) | ✅ Fixed |
| 7 | `Class1.cs` x3 | Placeholder files in Investors.Api, Investors.Contracts, Investors.Models | ✅ Deleted |

### Noted (Not Fixed — Established Patterns)

| # | File | Issue | Reason |
|---|------|-------|--------|
| 8 | `InvestorCommandController.cs` | Raw EF entities as `[FromBody]` params | Established project convention across all modules |
| 9 | `DocumentFacadeController.cs` | Cross-domain coupling (Maintenance, Reporting services) | Intentional facade orchestration pattern |
| 10 | Multiple facades | TODO comments for future work (OTP wiring, trade queries) | Deferred to future phases |
| 11 | Query vs Facade controllers | Inconsistent async patterns (direct return vs async/await) | Both are valid approaches |

---

## Phase 4 — Maintenance Module

### Notes

- One `AsNoTracking()` candidate on `GetDocumentByIdAsync` — reverted; entity may be modified downstream
- All entity models have correct `[JsonIgnore]` on navigation properties
- Import ordering correct across all files
- No Class1.cs placeholder files
- No magic numbers requiring extraction

---

## Phase 5 — Trades Module

### Low / Style

| # | File | Issue | Status |
|---|------|-------|--------|
| 1 | `DebitOrderOrchestrationService.cs:6` | Unused import: `System.Text.RegularExpressions` | ✅ Fixed |

### Notes

- All entity models have correct `[JsonIgnore]` on navigation properties
- Import ordering correct across all files
- No Class1.cs placeholder files
- Magic numbers already extracted to named constants
- Entity-returning query methods correctly omit `AsNoTracking()` for downstream modifications

---

## Phase 6 — Reporting + Integrations + Notifications + BackgroundServices

### Medium

| # | File | Issue | Status |
|---|------|-------|--------|
| 1 | `IntegrationsCommandService.cs:73` | Missing `AsNoTracking()` on post-save re-fetch query (used only for DTO construction) | ✅ Fixed |

### Low / Style

| # | File | Issue | Status |
|---|------|-------|--------|
| 2 | `ScheduledProgramBase.cs:142` | Magic number `2000` for log message truncation — extracted to `MaxLogMessageLength` constant | ✅ Fixed |

### Notes

- All entity models have correct `[JsonIgnore]` on navigation properties
- No Class1.cs placeholder files
- Import ordering correct across all files
- Reporting/Notifications modules are clean — no issues found
