# EtfSA Developer Onboarding

This guide walks you through setting up and running the EtfSA application locally. It covers the three runnable components of the modern stack:

| Component | Technology | Default URL |
| :--- | :--- | :--- |
| **Backend API** | .NET 10 / C# 14 / ASP.NET Core | `http://localhost:5079` |
| **Background Services** | .NET 10 Worker Service (Quartz) | *(no HTTP endpoint)* |
| **Frontend** | React 19 / TypeScript 5.9 / Vite | `http://localhost:3000` |

---

## A. Repository

Clone the repository and initialise its Git submodules:

```powershell
git clone git@github.com:SingularSystems/etfsa-piped-finance.git
cd etfsa-piped-finance
git submodule update --init --recursive
```

> The submodules (`singular-server`, `singular-service`, `singular-web`) are legacy VB.NET libraries. They do not need to be built or run separately for the modern stack.

---

## B. Prerequisites

### .NET 10 SDK

Download and install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

Verify:
```powershell
dotnet --version   # Should be 10.x
```

### SQL Server

Install [SQL Server Developer Edition](https://www.microsoft.com/en-za/sql-server/sql-server-downloads).

If running multiple SQL instances, [additional configuration may be required](https://github.com/SingularSystems/singular-wiki/blob/42e3df10a5dd56f422d54afb599b0bd16f3da0bf/Neo/Guides/SqlServerConfig.md).

### Node.js

Install **Node.js 18.x or later** (LTS recommended).

If you don't have NVM, install it from [nvm-windows](https://github.com/coreybutler/nvm-windows/releases), then:
```powershell
nvm install lts
nvm use lts
```

After installing Node.js, enable Corepack so that Yarn 4 is available:
```powershell
corepack enable   # May require an admin terminal
```

### NuGet — Singular GitHub Packages

The backend depends on proprietary `Neo.*` NuGet packages hosted on [GitHub Packages](https://github.com/orgs/SingularSystems/packages). You must add the source **once** with a personal access token (PAT) that has the `read:packages` scope:

```powershell
dotnet nuget add source `
  --username YOUR_GITHUB_USERNAME `
  --password YOUR_GITHUB_PAT `
  --store-password-in-clear-text `
  --name "Singular GitHub" `
  "https://nuget.pkg.github.com/SingularSystems/index.json"
```

The solution's `nuget.config` (at `Server\EtfSA.Domain\nuget.config`) maps `Neo.*` packages to this source and everything else to `nuget.org`.

### Recommended IDEs

| Component | Recommended IDE | Notes |
| :--- | :--- | :--- |
| Backend | **Visual Studio 2022+** or **JetBrains Rider** | Open `Server\EtfSA.Domain\EtfSA.Domain.slnx` |
| Frontend | **VS Code** | Open the workspace file `EtfSA.Neo.App\etfsa-neo-app.code-workspace` |

---

## C. Database

### Shared Development Databases

See [`Documentation/Databases.md`](Databases.md) for server/database details per environment. For day-to-day development, the team typically connects to the shared **Dev** database:

| SQL Instance | Database |
| :--- | :--- |
| `SINGSQLJHBDEV\SQL17` | `EtfSA_Neo_Dev` |
| `SINGSQLJHBDEV\SQL17` | `EtfSA_Tau` |

### Local Database (Optional)

If you prefer a local SQL Server instance:

1. Create a new database (e.g. `EtfSA`).
2. Apply the schema — there are no EF Core migration files committed to the repository. Ask your team lead for the latest database backup or schema script.
3. Seed lookup data using the scripts in `scripts/`:
   ```powershell
   # Edit run_seed.ps1 to match your server/database name, then:
   .\scripts\run_seed.ps1
   ```
   The seed script (`scripts/seed-data-transfer.sql`) inserts reference data such as countries, provinces, investor types, and investor statuses.

---

## D. Backend API

### Solution

Open the backend solution:
```
Server\EtfSA.Domain\EtfSA.Domain.slnx
```

This solution contains **30 projects** organised into domain modules using a CQRS-lite pattern:

| Module | Projects |
| :--- | :--- |
| Core | `EtfSA.Core.{Api, App, Contracts, Models}` |
| Security | `EtfSA.Security.{Api, App, Contracts, Models}` |
| Investors | `EtfSA.Investors.{Api, App, Contracts, Models}` |
| Maintenance | `EtfSA.Maintenance.{Api, App, Contracts, Models}` |
| Trades | `EtfSA.Trades.{Api, App, Contracts, Models}` |
| Integrations | `EtfSA.Integrations.{Api, App, Contracts, Models}` |
| Reporting | `EtfSA.Reporting.{Api, App, Models}` |
| Notifications | `EtfSA.Notifications.{App, Models}` |
| BackgroundServices | `EtfSA.BackgroundServices` |

### NuGet Restore

From the repository root, restore packages (this includes `Neo.*` from Singular GitHub):
```powershell
dotnet restore Server\EtfSA.Domain\EtfSA.Domain.slnx
```

### User Secrets

The API uses [.NET User Secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets) for sensitive configuration. Secrets are **not** stored in source control.

Navigate to the API project:
```powershell
cd Server\EtfSA.Domain\EtfSA.Core.Api
```

**Minimum required secrets** (get actual values from your team lead):
```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=EtfSA;Trusted_Connection=True;TrustServerCertificate=True"
dotnet user-secrets set "NotificationSettings:EmailSender:SendGridApiKey" "SG.your-key-here"
```

**Additional secrets** (needed for full functionality):
```powershell
# SMS (Cellfind)
dotnet user-secrets set "SmsSender:Username" "..."
dotnet user-secrets set "SmsSender:Password" "..."
dotnet user-secrets set "SmsSender:From" "..."

# TAU Integration
dotnet user-secrets set "TauApi:BaseUrl" "..."
dotnet user-secrets set "TauApi:Username" "..."
dotnet user-secrets set "TauApi:Password" "..."
```

To view all configured secrets:
```powershell
dotnet user-secrets list
```

### Build

```powershell
dotnet build Server\EtfSA.Domain\EtfSA.Domain.slnx
```

### Run the API

From the repository root:
```powershell
dotnet run --project Server\EtfSA.Domain\EtfSA.Core.Api
```

The API will start on **http://localhost:5079**.

| URL | Description |
| :--- | :--- |
| http://localhost:5079/swagger | Swagger UI (Development only) |
| http://localhost:5079/api | API base path (used by the frontend) |

> **CORS:** The API is configured to accept requests from `http://localhost:3000` (the frontend dev server).

---

## E. Background Services

The `EtfSA.BackgroundServices` project is a .NET Worker Service that runs scheduled jobs via Quartz. It handles:

- **SystemProgram** — system-level scheduled tasks
- **SmsScheduledProgram** — outbound SMS delivery
- **TauSynchronisationProgram** — TAU platform data sync
- **HyphenScheduleProgram** — Hyphen API integration
- **TradeRequestScheduleProgram** — trade request processing
- **StatementScheduleProgram** — investor statement generation
- **CheckQueryScheduleProgram** — scheduled check queries
- **InvestorDocumentImporterProgram** — document import from file system
- **RecurringTradeDiscrepancyProgram** — recurring trade discrepancy checks
- **GlobalScheduleProgram** — global scheduling tasks

### User Secrets

The BackgroundServices project has its own User Secrets ID. Navigate to it and set the required secrets:

```powershell
cd Server\EtfSA.Domain\EtfSA.BackgroundServices
```

**Minimum required:**
```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=EtfSA;Trusted_Connection=True;TrustServerCertificate=True"
dotnet user-secrets set "ConnectionStrings:TauConnection" "Server=YOUR_SERVER;Database=EtfSA_Tau;Trusted_Connection=True;TrustServerCertificate=True"
```

**Additional secrets** (for integration features):
```powershell
# SMTP
dotnet user-secrets set "Smtp:Host" "..."
dotnet user-secrets set "Smtp:Username" "..."
dotnet user-secrets set "Smtp:Password" "..."
dotnet user-secrets set "Smtp:FromAddress" "..."

# TAU Integration
dotnet user-secrets set "TauApi:BaseUrl" "..."
dotnet user-secrets set "TauApi:Username" "..."
dotnet user-secrets set "TauApi:Password" "..."

# Hyphen Integration
dotnet user-secrets set "HyphenApi:AccessKey" "..."
dotnet user-secrets set "HyphenApi:SecretKey" "..."

# SMS (Cellfind)
dotnet user-secrets set "SmsSender:Username" "..."
dotnet user-secrets set "SmsSender:Password" "..."
dotnet user-secrets set "SmsSender:From" "..."
```

### Run

```powershell
dotnet run --project Server\EtfSA.Domain\EtfSA.BackgroundServices
```

> **Note:** The Background Services can run independently of the API. For typical frontend development you do not need to run this — it is only required when working on or testing scheduled jobs and integrations.

---

## F. React Frontend

The frontend is a **React 19** single-page application built with **Vite** and **TypeScript 5.9**. It uses **Yarn 4** as the package manager (with a traditional `node_modules` linker — Plug'n'Play is not enabled).

### Open the Workspace

Open the VS Code workspace for full IDE integration (TypeScript SDK, Neo model generation):
```
EtfSA.Neo.App\etfsa-neo-app.code-workspace
```

### Install Dependencies

```powershell
cd EtfSA.Neo.App
corepack enable      # Only needed once; may require an admin terminal
yarn install
```

### Runtime Configuration

The frontend loads its configuration at runtime from **`public/config.json`**:

```json
{
    "apiPath": "http://localhost:5079/api",
    "oldSitePath": "http://localhost:8080",
    "researchPageUrl": "https://etfsa.co.za/information-centre/investor-education/",
    "brokerBankDetails": { ... },
    "enableKYCDDRegistrations": true,
    "KYCDDBaseRegistrationUrl": "https://etfsa.kycdd.co.za/client/"
}
```

The most important setting is **`apiPath`** — it must point to your running backend API. The default (`http://localhost:5079/api`) works out of the box if you followed Section D.

### Environment Files

| File | Purpose |
| :--- | :--- |
| `.env` | Local dev settings: `PORT=3000`, `BROWSER=none` |
| `.env.uat` | UAT build overrides (sets base path to `/EtfSA_UAT`) |

### Start the Dev Server

```powershell
yarn start
```

The frontend runs on [http://localhost:3000](http://localhost:3000).

### Build Commands

```powershell
yarn build           # Production build (type-checks with tsc, then builds with Vite)
yarn build:uat       # UAT build (base path = /EtfSA_UAT)
yarn lint            # Run ESLint on src/
yarn lint:fix        # Run ESLint with auto-fix
```

---

## G. Verification

Once the backend API and frontend are both running:

1. **Backend** — Open [http://localhost:5079/swagger](http://localhost:5079/swagger) and verify the Swagger UI loads with API endpoints listed.
2. **Frontend** — Open [http://localhost:3000](http://localhost:3000) and verify the login page appears.
3. **Full-stack** — Log in with test credentials (ask your team lead) to confirm the frontend can communicate with the API and data loads correctly.

### Troubleshooting

| Problem | Solution |
| :--- | :--- |
| `dotnet restore` fails with 401 for `Neo.*` packages | Add the Singular GitHub NuGet source with a valid PAT — see [Section B](#nuget--singular-github-packages). |
| API starts but Swagger doesn't load | Ensure `ASPNETCORE_ENVIRONMENT` is set to `Development` (this is the default in `launchSettings.json`). |
| Frontend shows network errors | Check that the API is running on port 5079 and that `public/config.json` has `apiPath` set to `http://localhost:5079/api`. |
| `yarn install` fails or `yarn` not found | Run `corepack enable` in an admin terminal, then retry. The project requires Yarn 4.9.1 (bundled in `.yarn/releases/`). |
| SQL connection errors | Verify your connection string in User Secrets. Use `dotnet user-secrets list` to check. Ensure SQL Server is running and the database exists. |

---

## H. Useful Commands

All commands are run from the **repository root** unless otherwise noted.

### Backend

| Command | Description |
| :--- | :--- |
| `dotnet restore Server\EtfSA.Domain\EtfSA.Domain.slnx` | Restore NuGet packages |
| `dotnet build Server\EtfSA.Domain\EtfSA.Domain.slnx` | Build the entire solution |
| `dotnet run --project Server\EtfSA.Domain\EtfSA.Core.Api` | Run the API (http://localhost:5079) |
| `dotnet run --project Server\EtfSA.Domain\EtfSA.BackgroundServices` | Run the Background Services worker |
| `dotnet test Server\EtfSA.Domain\EtfSA.Domain.slnx` | Run all unit tests (xUnit v3) |
| `cd Server\EtfSA.Domain\EtfSA.Core.Api && dotnet user-secrets list` | List API user secrets |
| `cd Server\EtfSA.Domain\EtfSA.BackgroundServices && dotnet user-secrets list` | List BackgroundServices user secrets |

### Frontend

| Command | Description |
| :--- | :--- |
| `cd EtfSA.Neo.App && yarn install` | Install dependencies |
| `cd EtfSA.Neo.App && yarn start` | Start Vite dev server (http://localhost:3000) |
| `cd EtfSA.Neo.App && yarn build` | Production build |
| `cd EtfSA.Neo.App && yarn build:uat` | UAT build |
| `cd EtfSA.Neo.App && yarn lint` | Run ESLint |
| `cd EtfSA.Neo.App && yarn lint:fix` | Run ESLint with auto-fix |