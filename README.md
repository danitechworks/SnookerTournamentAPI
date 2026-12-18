# Snooker Tournament API

An ASP.NET Core Web API for managing snooker players, tournament registrations, and match draws. This project was developed for the individual Test-Driven Development assignment at Systementor.

## Prerequisites

- .NET 8 SDK
- A local SQL Server instance reachable at `localhost`
- A Windows account with permission to connect to SQL Server and create the application database

The automated tests use their own test data and can run without SQL Server.

## Run the API

Clone the repository and run these commands from a terminal:

```powershell
git clone https://github.com/danitechworks/SnookerTournamentAPI.git
cd SnookerTournamentAPI
dotnet run --project SnookerTournamentAPI/SnookerTournamentAPI.csproj --launch-profile http
```

Open [Swagger UI](http://localhost:5233/swagger) to try the endpoints.

The API uses the following default connection string in [appsettings.json](SnookerTournamentAPI/appsettings.json):

```text
Server=localhost;Database=SnookerMatchDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True
```

On startup, Entity Framework Core applies the SQL Server migrations and creates the database if needed. The application adds sample players and the **Karlstad Snooker Open** tournament when the relevant tables are empty. The sample players are available for manual testing in Swagger and can be registered for the tournament there.

## API endpoints

| Method | Path | Purpose |
|---|---|---|
| GET | `/api/players` | List players |
| GET | `/api/players/{id}` | Retrieve a player by ID |
| POST | `/api/players` | Create a player using a first name, last name, and email |
| GET | `/api/tournaments` | List tournaments |
| GET | `/api/tournaments/{id}` | Retrieve a tournament by ID |
| POST | `/api/tournaments/{id}/registrations` | Register a player for a tournament |
| GET | `/api/tournaments/{id}/players` | List a tournament's participants |
| POST | `/api/tournaments/{id}/draw` | Randomly pair participants into matches |

For tournament registration, put the tournament ID in the path and send the player ID as a JSON number, such as `1`. A successful registration logs a confirmation. Each tournament allows up to 16 participants. A draw requires at least eight participants and an even participant count.

## Run the tests

From the repository root, run both test projects:

```powershell
dotnet test SnookerTournamentAPI.UnitTests/SnookerTournamentAPI.UnitTests.csproj
dotnet test SnookerTournamentAPI.IntegrationTests/SnookerTournamentAPI.IntegrationTests.csproj
```

- **Unit tests** use xUnit and Moq to exercise service behavior with controlled dependencies.
- **Integration tests** use xUnit, `WebApplicationFactory`, and `HttpClient` to exercise API endpoints against an isolated SQLite in-memory database. Each test resets the database and creates the data it needs. The notification test uses a recording notifier to verify the confirmation request.

## Project documentation

- [Test plan](SnookerTournamentAPI/Documents/TestPlan.md)
- [Acceptance assessment](SnookerTournamentAPI/Documents/AcceptanceAssessment.md)
- [Bug report](SnookerTournamentAPI/Documents/BugReport.md)
