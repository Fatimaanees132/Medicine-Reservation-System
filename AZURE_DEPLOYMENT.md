# Azure deployment notes (MediReserve)

The application is configured to run behind ASP.NET Core hosting and reads `ConnectionStrings__DefaultConnection` from Azure App Service application settings when supplied. `appsettings.Azure.json` is a safe template, not a live cloud database configuration.

## Deploy
1. Create an Azure App Service using the .NET 8 runtime (Linux or Windows).
2. Configure `ASPNETCORE_ENVIRONMENT=Azure` and set `ConnectionStrings__DefaultConnection` to a persistent database connection string.
3. Do not use the local SQLite file as a multi-instance production database. For production, provision Azure SQL and migrate the EF Identity schema; the current Dapper SQL repositories use SQLite-specific SQL and must be migrated before switching providers.
4. Publish the `MediReserve.csproj` project and deploy the publish output to the App Service.
5. Enable HTTPS and verify login, medicine search, reservations, and SignalR over HTTPS/WebSockets.

A real Azure deployment cannot be completed from this project archive alone: it requires the owner's Azure subscription, database resource, and deployment credentials. No credentials are stored in this repository.
