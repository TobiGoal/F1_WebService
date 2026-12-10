# F1 web service

Requires .NET 10 and MySQL. Execute database.sql once in MySQL Workbench.
Set ConnectionStrings:F1 in your ignored appsettings.Development.json.

## Import data, then exit

```powershell
dotnet run -- --environment Development --import 2024
```

ImportService.cs downloads OpenF1 data and inserts or updates MySQL rows.
Requests pause two seconds apart and retry HTTP 429 up to three times.
Previously saved rows remain if a request fails; repeating the import updates them.

## Start the HTTP server

```powershell
dotnet run -- --environment Development
```

The server listens at http://localhost:5050 and reads saved data without importing.

- Program.cs: selects import mode or starts the server
- DbManager.cs: MySQL SELECT methods such as GetDrivers, GetDriver, GetTrack and GetRaces
- Controllers/F1Controller.cs: [HttpGet] endpoints calling DbManager
- ImportService.cs: the separate import logic
- Models/: one file per OpenF1 model

## GET endpoints

- /api/seasons/2024
- /api/seasons/2024/races/1
- /api/seasons/2024/standings
- /api/drivers/9472
- /api/drivers/9472/4
- /api/tracks/9472

Driver and track routes use an OpenF1 session key. Track details come from the race
row because there is no separate tracks table. Race detail routes use the chronological
round number within the saved season. Standings refer to the latest race with saved
results, which can be older when the import is incomplete. Empty upstream responses
do not delete existing rows. ImportYear and ImportOnStartup settings are no longer used.

Vue's /api proxy forwards requests to this service. Its existing URLs and response
fields are preserved. For production, configure the same reverse proxy.

DbManager uses Entity Framework Core and LINQ. F1DbContext exposes DbSet properties and maps the existing MySQL schema. Contexts are scoped per HTTP request. No automatic migrations or schema creation run. ImportService remains the separate SQL upsert importer.

`GET /api/quiz/users` returns saved quiz results ordered by score descending, then username. `POST /api/quiz/users` accepts JSON `{ "username": "Test", "saison": 2024, "quiz_score": 10 }`. It returns 201 with the saved row and generated `user_id`, 400 for invalid input, or 409 for an existing username. Score defaults to zero when omitted. Execute the `quiz_user` CREATE TABLE statement in `database.sql` first if the table is missing. Existing tables are not migrated automatically. Each username has one row across all seasons; this endpoint does not overwrite existing scores.
