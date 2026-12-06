# EF-Core-Assignment-2-EventHub

Install the .NET 10 SDK and SQL Server or SQL Server LocalDB.
From this project folder, run:

```powershell
dotnet run
```

The default database is `EfCoreAssignment2` on `(localdb)\MSSQLLocalDB`.
To use another server, set the connection string before running:

```powershell
$env:EFCORE_CONNECTION_STRING = 'Server=localhost;Database=EfCoreAssignment2;Trusted_Connection=True;TrustServerCertificate=True'
dotnet run
```

Use a login with permission to create the database and keep credentials out of Git.

The app creates the EventHub schema and queries the organizer and attendee tables. Organizer and Attendee use annotations. The other entities use Fluent API.
