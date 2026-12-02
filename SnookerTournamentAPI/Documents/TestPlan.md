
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

### Out of Scope
- Performance testing
- Security testing
- User interface testing

## 2. Test Objects
- PlayerService: player registration and retrieval (KRAV-01, KRAV-02)
- TournamentService: tournament registration, participants and draw (KRAV-03 – KRAV-07)
- PlayersController and TournamentsController: tested through the API in integration tests

## 3. Test Levels 

### Unit Testing
Unit testing will be performed on the PlayerService and TournamentService classes to ensure that they function correctly in isolation.

### Integration Testing
Integration testing will be performed on the API endpoints to ensure that they work correctly when interacting with the services and database.

### Test-Driven Development (TDD)
Red–Green–Refactor will be applied when implementing new business rules. First a failing test is written (Red), then the minimum code to make it pass (Green), then the code is cleaned up while all tests still pass (Refactor).

## 4. Test Environment

<!--
- Which development and testing tools will be used?
- Which frameworks and databases will be used?
- How will the integration test environment be isolated?
-->

| Component | Tool / Technology |
|---|---|
| Development environment | |
| Application framework | |
| Unit testing framework | |
| Mocking framework | |
| Integration testing framework | |
| Application database | |
| Test database | |
| Manual API testing | |
| Version control | |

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


### Integration Test Cases

| Test ID | Requirement | Description | Expected Result |
|---|---|---|---|
| IT-001 | | | | 
| IT-002 | | | |

## 6. Test Data
- Unit tests create their own objects in the Arrange step. Helper methods are used to create lists of players. No database is used.
- Integration tests use a separate, isolated test database, never SnookerMatchDb.
- Each test creates the data it needs and uses unique emails, so tests do not depend on each other or on the seed data.
- Tests can be run repeatedly with the same result.

## 7. Risks
Risks are potential problems that could affect the quality of the system or the reliability of the tests. The following table lists identified risks and their mitigation strategies.
<!--
- What could affect the reliability of the tests?
- What potential problems could affect system quality?
- How can these risks be reduced?
-->

| Risk ID | Description | Mitigation |
|---|---|---|
| R-001 | | |
| R-002 | | |

## 8. Acceptance Criteria
Acceptance criteria are the conditions that must be met for the system to be accepted by the stakeholders. The following table lists the acceptance criteria for the Snooker Tournament API.
<!--
- What conditions must be met before the system is accepted?
- Which functional requirements must be fulfilled?
- What conditions must the automated tests satisfy?
- Include the VG requirement if applicable.
-->
