
# Test Plan – Snooker Tournament API

**Author:** Dannell Bayer
**Date:** 2026-12-02

## 1. Purpose and Scope

### Purpose
The purpose of this test plan is to ensure that the Snooker Tournament API functions as expected and meets the specified requirements.

### In Scope
- Player registration and retrieval
- Tournament registration, participants and draw
- API endpoints for players and tournaments
- Registration confirmation notifications (KRAV-VG01)

### Out of Scope
- Performance testing
- Security testing
- User interface testing

## 2. Test Objects
- PlayerService: player registration and retrieval (KRAV-01, KRAV-02)
- TournamentService: tournament registration, participants and draw (KRAV-03 – KRAV-07)
- PlayersController and TournamentsController: tested through the API in integration tests

### Existing and New Functionality
- **Existing functionality:** KRAV-02, KRAV-03, KRAV-06
- **New functionality (implemented with TDD):** KRAV-01 validation, KRAV-04, KRAV-05, KRAV-07

### Interpretations and Decisions
- KRAV-01 is interpreted as FirstName, LastName and Email being required.
- A nonexistent tournament in KRAV-06 returns 404 instead of an empty list.

## 3. Test Levels 

### Unit Testing
Unit testing will be performed on the PlayerService and TournamentService classes to ensure that they function correctly in isolation.

### Integration Testing
Integration testing will be performed on the API endpoints to ensure that they work correctly when interacting with the services and database.

### Test-Driven Development (TDD)
Red–Green–Refactor will be applied when implementing new business rules. First a failing test is written (Red), then the minimum code to make it pass (Green), then the code is cleaned up while all tests still pass (Refactor).

## 4. Test Environment

Integration tests use a SQLite in-memory database. TestWebApplicationFactory keeps the database connection open for the lifetime of the test class and closes it when the class finishes. The database is cleared before each test, so every test starts with its own data. The application’s SQL Server database (SnookerMatchDb) is separate from the test environment.

| Component | Tool / Technology |
|---|---|
| Development environment | Visual Studio 2022 |
| Application framework | .NET 8.0 |
| Unit testing framework | xUnit |
| Mocking framework | Moq |
| Integration testing framework | xUnit, WebApplicationFactory, HttpClient |
| Application database | SQL Server |
| Test database | SQLite in-memory |
| Manual API testing | Swagger /Postman |
| Version control | Git |

## 5. Test Cases

### Unit Test Cases

| Test ID | Requirement | Description | Expected Result |
|---|---|---|---|
| UT-001 | KRAV-01 | Register a new player with an unregistered email | PlayerService.CreateAsync returns a new player object |
| UT-002 | KRAV-01 | Register a player with existing email | PlayerService.CreateAsync throws DuplicateEmailException |
| UT-003 | KRAV-01 | Register a player without first name | PlayerService.CreateAsync throws ArgumentException |
| UT-004 | KRAV-01 | Register a player without last name | PlayerService.CreateAsync throws ArgumentException |
| UT-005 | KRAV-01 | Register a player without an email | PlayerService.CreateAsync throws ArgumentException |
| UT-006 | KRAV-02 | Retrieve all players | PlayerService.GetAllAsync returns a list of all players |
| UT-007 | KRAV-02 | Retrieve a player by ID | PlayerService.GetByIdAsync returns the correct player object |
| UT-008 | KRAV-02 | Retrieve a player by nonexistent ID | PlayerService.GetByIdAsync returns null |
| UT-009 | KRAV-03 | Registered player can register for a tournament | TournamentService.RegisterPlayerAsync returns RegistrationResult.Success |
| UT-010 | KRAV-03 | Unregistered player can not register for a tournament | TournamentService.RegisterPlayerAsync returns RegistrationResult.PlayerNotFound |
| UT-011 | KRAV-03 | Register a player for a tournament that does not exist | TournamentService.RegisterPlayerAsync returns RegistrationResult.TournamentNotFound |
| UT-012 | KRAV-04 | A registered player can register for a tournament only once | TournamentService.RegisterPlayerAsync returns RegistrationResult.AlreadyRegistered |
| UT-013 | KRAV-05 | A tournament with 16 players cannot be registered for when a 17th player tries to register | TournamentService.RegisterPlayerAsync returns RegistrationResult.TournamentFull |
| UT-014 | KRAV-05 | A tournament with 15 players allows a 16th player to register | TournamentService.RegisterPlayerAsync returns RegistrationResult.Success |
| UT-015 | KRAV-06 | Retrieve all players from an existing tournament | TournamentService.GetPlayersAsync returns a list of all tournament players |
| UT-016 | KRAV-06 | Retrieve all players from a nonexistent tournament | TournamentService.GetPlayersAsync throws KeyNotFoundException |
| UT-017 | KRAV-07 | Draw with 8 registered players | TournamentService.DrawMatchesAsync returns 4 matches |
| UT-018 | KRAV-07 | Draw with 16 registered players | TournamentService.DrawMatchesAsync returns 8 matches |
| UT-019 | KRAV-07 | Draw with 6 registered players (too few) | TournamentService.DrawMatchesAsync throws InvalidOperationException |
| UT-020 | KRAV-07 | Draw with 7 registered players (too few and odd) | TournamentService.DrawMatchesAsync throws InvalidOperationException |
| UT-021 | KRAV-07 | Draw with 9 registered players (odd)| TournamentService.DrawMatchesAsync throws InvalidOperationException |
| UT-022 | KRAV-07 | Each player appears in draw| Every registered player appears exactly once across all matches |
| UT-023 | KRAV-VG01 | 	Confirmation is sent when a player registers for a tournament | INotificationService.SendRegistrationConfirmationAsync is called exactly once with the registered player |
| UT-024 | KRAV-VG01 | Confirmation is not sent when a player is already registered for the same tournament | INotificationService.SendRegistrationConfirmationAsync is never called |
| UT-025 | KRAV-VG01 | Confirmation is not sent when a player attempts to register for a tournament with 16 registered players | INotificationService.SendRegistrationConfirmationAsync is never called |


### Integration Test Cases

| Test ID | Requirement | Description | Expected Result |
|---|---|---|---|
| IT-001 | KRAV-02 | Retrieve all players when the test database contains no players | GET /api/players returns HTTP 200 OK with an empty JSON array (`[]`). |
| IT-002 | KRAV-02 | Retrieve a specific player by ID when the test database contains two players | GET /api/players/{id} returns HTTP 200 OK with correct player and ID |
| IT-003 | KRAV-01 | Register a new player through the API and retrieve the saved player | GET /api/players/{id} returns HTTP 200 OK with the submitted first name, last name, and email, , and the GET returns 200 OK with the submitted details. |
| IT-004 | KRAV-03, KRAV-06 | Register an existing player for a tournament and retrieve its participants | POST /api/tournaments/{tournamentId}/registrations succeeds, and GET /api/tournaments/{tournamentId}/players returns HTTP 200 OK with the registered player in the participant list |
| IT-005 | KRAV-03 | Attempt to register a nonexistent player for an existing tournament with no participants | POST /api/tournaments/{tournamentId}/registrations returns HTTP 404 Not Found, and GET /api/tournaments/{tournamentId}/players returns an empty list |
| IT-006 | KRAV-VG01 | Successfully register a player through the API with a recording test notifier | POST /api/tournaments/{tournamentId}/registrations returns HTTP 200 OK, and the test notifier records exactly one confirmation for the registered player |
| IT-007 | KRAV-01 | Register a new player with a client-supplied ID | POST /api/players returns HTTP 201 Created with a database-generated ID instead of the client-supplied ID. |
| IT-008 | KRAV-01 | Attempt to register a new player without a first name, last name, or email (one missing field per request) | POST /api/players returns HTTP 400 Bad Request |
| IT-009 | KRAV-06 | Retrieve participants for a nonexistent tournament | GET /api/tournaments/{tournamentId}/players returns HTTP 404 Not Found |
| IT-010 | KRAV-07 | Attempt a draw with 6, 7, or 9 registered players | POST /api/tournaments/{tournamentId}/draw returns HTTP 400 Bad Request for each invalid participant count |

### VG Test Analysis – Registration Confirmations (KRAV-VG01)

UT-023 verifies that a successful tournament registration requests exactly one confirmation for the registered player. UT-024 and UT-025 verify that no confirmation is requested when a registration is rejected because the player is already registered or the tournament is full.

The unit tests use Moq to replace INotificationService. This isolates the decision made by TournamentService and lets the tests check how often the notifier was called and which player it received.

IT-006 sends a registration request through the API using WebApplicationFactory and an isolated SQLite in-memory database. The test checks that the API returns HTTP 200 OK and that a recording notifier receives exactly one confirmation for the registered player. This verifies that the HTTP endpoint, registration service, database, and notification call work together.

The application’s notification service logs the confirmation. The integration test replaces it with a recorder that stores the player ID in memory, so the test can verify the confirmation without sending a real message.

## 6. Test Data
- Unit tests create their own objects in the Arrange step. Helper methods are used to create lists of players. No database is used.
- Integration tests use a separate, isolated test database, never SnookerMatchDb.
- Each test creates the data it needs and uses unique emails, so tests do not depend on each other or on the seed data.
- Tests can be run repeatedly with the same result.

## 7. Risks
Risks are potential problems that could affect the quality of the system or the reliability of the tests. The following table lists identified risks and their mitigation strategies.

| Risk ID | Description | Mitigation |
|---|---|---|
| R-001 | Test data might not be representative of real-world scenarios | Use a diverse set of test data that reflects various use cases |
| R-002 | Random tournament draws cause unreliable test results | Verify draw rules independently of the specific player order 
| R-003 | External dependencies affect unit test results | Isolate dependencies using Moq |

## 8. Acceptance Criteria
The system will be considered accepted when:

- All requirements KRAV-01–KRAV-07 are fulfilled.
- KRAV-VG01 is fulfilled.
- All automated unit and integration tests pass.
- Tests are independent and repeatable.
- Integration tests use an isolated test database.
- The application can be started and tested without code modifications.
- New business rules have been implemented using TDD.
