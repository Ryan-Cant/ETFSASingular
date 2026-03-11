---
applyTo: "**/*"
---

## Neo

The Neo framework is a set of NuGet packages providing the following functionality.

### Backend

#### Packages

- [Neo.Analyzers](https://github.com/SingularSystems/neo-packages/pkgs/nuget/Neo.Analyzers): Code analysis rules
- [Neo.AuthorisationServer.Api](https://github.com/SingularSystems/neo-packages/pkgs/nuget/Neo.AuthorisationServer.Api) and `Neo.AuthorisationServer.*`: Authorisation
- [Neo.Azure.Blob](https://github.com/SingularSystems/neo-packages/pkgs/nuget/Neo.Azure.Blob): Blob management
- [Neo.Azure.KeyVault](https://github.com/SingularSystems/neo-packages/pkgs/nuget/Neo.Azure.KeyVault): Secrets management
- [Neo.Azure.ServiceBus](https://github.com/SingularSystems/neo-packages/pkgs/nuget/Neo.Azure.ServiceBus): Service bus management
- [Neo.Core](https://github.com/SingularSystems/neo-packages/pkgs/nuget/Neo.Core): Core utilities
- [Neo.DbScriptRunner](https://github.com/SingularSystems/neo-tools/pkgs/nuget/Neo.DbScriptRunner): Auditable SQL data adjustments in production using [DbUp](https://www.nuget.org/packages/dbup).
- [Neo.Identity.Api.OpenIddict](https://github.com/SingularSystems/neo-packages/pkgs/nuget/Neo.Identity.Api.OpenIddict) and `Neo.Identity.*`: Identity/authentication
- [Neo.Jobs](https://github.com/SingularSystems/neo-packages/pkgs/nuget/Neo.Jobs): Background job scheduling
- [Neo.Model](https://github.com/SingularSystems/neo-packages/pkgs/nuget/Neo.Model): Entity base classes, DbContext helpers
- [Neo.Model.SqlServer](https://github.com/SingularSystems/neo-packages/pkgs/nuget/Neo.Model.SqlServer): SQL Server integration
- [Neo.Model.Swagger](https://github.com/SingularSystems/neo-packages/pkgs/nuget/Neo.Model.Swagger): API documentation
- [Neo.NotificationServer.Api](https://github.com/SingularSystems/neo-packages/pkgs/nuget/Neo.NotificationServer.Api) and `Neo.NotificationServer.*`: Notifications
- [Neo.Reporting.Api](https://github.com/SingularSystems/neo-packages/pkgs/nuget/Neo.Reporting.Api) and `Neo.Reporting.*`: Report/PDF generation

### Frontend

#### Packages

- [@singularsystems/neo-core](https://www.npmjs.com/package/@singularsystems/neo-core): Core functionality for the Neo client library
- [@singularsystems/neo-authorisation](https://www.npmjs.com/package/@singularsystems/neo-authorisation): the front end client for the neo authorisation server service.
- [@singularsystems/neo-canvas-grid](https://www.npmjs.com/package/@singularsystems/neo-canvas-grid): the Neo canvas grid.
- [@singularsystems/neo-integrity-checking](https://www.npmjs.com/package/@singularsystems/neo-integrity-checking): integrity checking.
- [@singularsystems/neo-notifications](https://www.npmjs.com/package/@singularsystems/neo-notifications): the Neo notification server.
- [@singularsystems/neo-react](https://www.npmjs.com/package/@singularsystems/neo-react): React application logic and components for the Neo client library
- [@singularsystems/neo-react-services](https://www.npmjs.com/package/@singularsystems/neo-react-services): Neo React services
- [@singularsystems/neo-reporting](https://www.npmjs.com/package/@singularsystems/neo-reporting): the Neo reporting server

### DB Script Runner

For auditable SQL data adjustments.

1. Create script in: `Server/DbScriptRunner/Scripts/<environment>/<server>/<year>/<month>/`
1. Name format: `dd_nn_TICKET-description.sql`
1. Add expected row count comments to row affecting statements
1. Submit PR for review
1. Scripts execute automatically post-merge

#### Script Standards

- No PII
- No transaction statements (runner handles these)
- Use `USE [DatabaseName]` or fully qualified names



