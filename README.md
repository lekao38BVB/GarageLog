# GarageLog

GarageLog is a .NET 10, Angular, and .NET Aspire vehicle maintenance tracker.

## Local prerequisites

- .NET SDK 10
- Node.js and npm
- SQL Server or SQL Server LocalDB
- Aspire workload/tools appropriate for the installed .NET SDK

Run the distributed application with:

```powershell
dotnet run --project src\GarageLog.AppHost
```

The Aspire AppHost starts the Identity API, Garage API, and Angular development
server together. Open the `GarageLog Web` resource URL from the Aspire dashboard
(the local frontend listens on port 4200).

The Aspire AppHost reads the development database connection from
`src\GarageLog.AppHost\appsettings.Development.json` under
`ConnectionStrings:GarageLog` and passes it to both APIs. For other environments,
set the `ConnectionStrings__GarageLog` environment variable or an equivalent
configuration value. Do not commit credentials.

In Development, Swagger UI is available at `/swagger` for both APIs, with OpenAPI JSON at `/swagger/v1/swagger.json`.

In Development, either API initializes the SQL Server schema and seeds the same local demo data. The demo account is:

- Email: `demo@garagelog.local`
- Password: `GarageLog123!`

Body:
{
  "email": "demo@garagelog.local",
  "password": "GarageLog123!"
}

This seed runs only in Development.