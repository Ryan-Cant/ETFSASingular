# EtfSA Developer Onboarding

## A. REPOSITORY

Clone the repository and initialise submodules:
```powershell
git clone git@github.com:SingularSystems/etfsa-piped-finance.git
cd etfsa-piped-finance
git submodule update --init --recursive
```

## B. PREREQUISITES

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

## C. BACKEND API

### Solution
Open the backend solution in Visual Studio or Rider:
```
Server\EtfSA.Domain\EtfSA.Domain.slnx
```

### User Secrets
The API requires configuration secrets that are **not** stored in source control. Set them using .NET User Secrets.

Navigate to the API project:
```powershell
cd Server\EtfSA.Domain\EtfSA.Core.Api
```

**Minimum required secrets** (get values from your team lead):
```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=EtfSA;Trusted_Connection=True;TrustServerCertificate=True"
dotnet user-secrets set "NotificationSettings:EmailSender:SendGridApiKey" "SG.your-key-here"
```

**Additional secrets** (needed for full functionality):
```powershell
# SMS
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

### Run the API
From the repository root:
```powershell
dotnet run --project Server\EtfSA.Domain\EtfSA.Core.Api
```

The API will start on **http://localhost:5079**. Swagger UI is available at [http://localhost:5079/swagger](http://localhost:5079/swagger).

## D. REACT FRONTEND

The project uses **Yarn 4** (configured via `packageManager` in `package.json`) and **Vite** as the build tool.

Open the workspace in VS Code:
```
EtfSA.Neo.App\etfsa-neo-app.code-workspace
```

Install dependencies and start the dev server:
```powershell
cd EtfSA.Neo.App
corepack enable      # May require admin terminal; optional if yarn works already
yarn install
yarn start
```

The frontend runs on [http://localhost:3000](http://localhost:3000) and connects to the API at `http://localhost:5079/api` (configured in `public/config.json`).

To run a production build:
```powershell
yarn build
```

## E. VERIFICATION

1. **Backend** — Open [http://localhost:5079/swagger](http://localhost:5079/swagger) and verify the Swagger UI loads
2. **Frontend** — Open [http://localhost:3000](http://localhost:3000) and verify the login page appears
3. **Connection** — Log in with test credentials to confirm the frontend can communicate with the API