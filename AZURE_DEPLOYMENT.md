# Azure deployment notes (MediReserve)

The application targets .NET 8 and can be published to Azure App Service. The project archive contains deployment preparation only; it is not connected to an Azure subscription and does not include deployment credentials.

## Before deployment

1. Create an Azure App Service using the .NET 8 runtime.
2. Configure `ASPNETCORE_ENVIRONMENT=Azure`.
3. Set `AdminBootstrap__Email` and `AdminBootstrap__Password` in App Service Configuration to create the first administrator on startup. Optionally set `AdminBootstrap__FullName`. Use a strong secret and do not commit it to source control. Remove or rotate the bootstrap password after initial setup.
4. Configure `ConnectionStrings__DefaultConnection` for the database selected for the deployment.
5. Publish `MediReserve.csproj` in Release mode and deploy the publish output. Enable HTTPS and WebSockets for SignalR.

## GitHub Actions deployment

The repository includes `.github/workflows/azure-deploy.yml`. To enable it, create an App Service, add the repository variable `AZURE_WEBAPP_NAME` with the exact App Service name, and add the App Service publish profile as the repository secret `AZURE_WEBAPP_PUBLISH_PROFILE`. A push to `main` or a manual workflow run will then build the .NET 8 project and deploy the publish output. The workflow cannot deploy until those Azure resources and GitHub settings exist.

## Database limitation

The current application uses SQLite and SQLite-specific Dapper SQL. The included `appsettings.Azure.json` is a template and still points to a local SQLite file. Do not switch the connection string to Azure SQL without migrating the Identity schema and rewriting/testing the Dapper SQL repositories for that provider. For a production multi-instance deployment, use a persistent supported database and complete that migration first.

## Verify after deployment

- Customer and Pharmacy registration/login and role-specific dashboards.
- Medicine search, stock updates and reservations.
- Admin login at `/Auth/Login?role=Admin` and the protected `/Admin` dashboard.
- Session-based last-search value and SignalR notifications over HTTPS/WebSockets.
- Database persistence, cache invalidation and reservation expiry.

A real Azure deployment cannot be completed from this source archive alone; it requires the project owner's Azure subscription, database resource and deployment credentials.
