# Snooker Tournament API

Individuell examination i **Testdriven utveckling (TDD)** – Systemutvecklare .NET, YH Akademin.

Projektet är ett **ASP.NET Core Web API** för att hantera spelare, snookerturneringar, tävlingsanmälningar och lottning av matcher.

Projektet bygger på ett tillhandahållet startprojekt där befintlig funktionalitet har verifierats och nya affärsregler har implementerats med hjälp av testdriven utveckling.

## Tekniker

- .NET 8 / ASP.NET Core Web API
- Entity Framework Core med SQL Server
- Code First och migrations
- Dependency Injection (DI)
- Controllers, services och repositories
- DTO (Data Transfer Object)
- Swagger för manuell API-testning
- xUnit för automatiserad testning
- Moq för isolering av beroenden
- WebApplicationFactory och HttpClient
- SQLite in-memory för integrationstestning

## Förutsättningar

- .NET 8 SDK och exempelvis Visual Studio
- En lokalt installerad och startad **SQL Server** som kan nås via `localhost`
- Behörighet att skapa databasen med Windows-autentisering

SQL Server krävs för att köra applikationen, men inte för att köra de automatiserade testerna.

## Kom igång

1. Klona repositoryt:

   ```bash
   git clone https://github.com/danitechworks/SnookerTournamentAPI.git
   ```

2. Öppna `SnookerTournamentAPI.slnx` i Visual Studio.

3. Kontrollera anslutningssträngen i `SnookerTournamentAPI/appsettings.json`:

   ```text
   Server=localhost;Database=SnookerMatchDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True
   ```

4. Starta **SnookerTournamentAPI** med utvecklingsprofilen `http` eller `https`.

5. Öppna Swagger. Med `http`-profilen är adressen normalt:

   **http://localhost:5233/swagger**

Vid uppstart använder `DataInitializer` Entity Framework Cores `MigrateAsync()` för att applicera befintliga migrations och skapa databasen om den saknas. Därefter läggs grunddata in om respektive tabell är tom.

Det behövs därför normalt inte något manuellt `Update-Database`.

**Obs:** SQL Server måste vara installerad, igång och tillgänglig. Om din instans inte heter `localhost` behöver anslutningssträngen anpassas.

## Grunddata

Vid första uppstart skapas turneringen **Karlstad Snooker Open** och nio spelare, exempelvis Ronnie O'Sullivan, Judd Trump och Mark Selby.

Spelarna är inte automatiskt anmälda till turneringen.

Grunddata används för manuell testning i Swagger. Automatiserade tester använder sin egen isolerade testdata.

## API-endpoints

| Metod | Endpoint | Beskrivning |
|---|---|---|
| GET | `/api/players` | Hämta alla spelare |
| GET | `/api/players/{id}` | Hämta spelare med ID |
| POST | `/api/players` | Registrera spelare |
| GET | `/api/tournaments` | Hämta turneringar |
| GET | `/api/tournaments/{id}` | Hämta turnering med ID |
| POST | `/api/tournaments/{id}/registrations` | Anmäl en spelare till turneringen |
| GET | `/api/tournaments/{id}/players` | Hämta turneringens deltagare |
| POST | `/api/tournaments/{id}/draw` | Lotta deltagare till matcher |

Vid anmälan tar `POST /api/tournaments/{id}/registrations` emot ett **heltal** (`playerId`) som JSON i request body, till exempel `1` – inte ett objekt som `{ "playerId": 1 }`.

## Krav och funktionalitet

Följande krav har implementerats eller verifierats genom testning enligt examinationsuppgiften:

| Krav | Beskrivning |
|---|---|
| KRAV-01 | Registrera spelare och förhindra dubbletter av e-postadresser |
| KRAV-02 | Hämta registrerade spelare |
| KRAV-03 | Anmäla spelare till turneringar |
| KRAV-04 | Förhindra dubbelanmälan till samma turnering |
| KRAV-05 | Begränsa antalet deltagare till 16 per turnering |
| KRAV-06 | Hämta turneringens deltagare |
| KRAV-07 | Lotta deltagare till matcher vid giltigt deltagarantal |
| KRAV-VG01 | Notifiering vid lyckad turneringsanmälan |

Lottning kräver minst åtta anmälda spelare och ett jämnt antal deltagare. Spelarna paras slumpmässigt ihop två och två och varje spelare förekommer exakt en gång.

## Testdriven utveckling (TDD)

Utvecklingen av ny funktionalitet har följt processen **Red–Green–Refactor**:

1. **Red** – Skriv ett test som misslyckas.
2. **Green** – Implementera kod som får testet att bli godkänt.
3. **Refactor** – Förbättra kodens struktur utan att ändra dess beteende.

Testfallen har utformats utifrån kravspecifikationen och omfattar positiva testfall, negativa testfall och gränsfall.

## Testning

### Enhetstester

Enhetstesterna använder **xUnit** och **Moq** för att testa affärslogiken isolerat från databasen och andra beroenden.

Repositoryinterfaces och notifieringstjänsten mockas för att kontrollera hur servicelagret hanterar olika scenarier.

Testerna följer strukturen **Arrange–Act–Assert**.

### Integrationstester

Integrationstesterna använder **xUnit**, **WebApplicationFactory** och **HttpClient** för att testa API:et genom HTTP-anrop.

En anpassad `TestWebApplicationFactory` ersätter SQL Server med en isolerad **SQLite in-memory-databas**.

Testerna verifierar bland annat:

- Kommunikation mellan applikationens olika lager
- Databasoperationer
- Validering av inkommande data
- HTTP-statuskoder och responsdata
- Notifiering vid lyckad turneringsanmälan

Integrationstesterna använder egen testdata och påverkar inte applikationens ordinarie databas `SnookerMatchDb`.

### Kör testerna

Testerna kan köras via Test Explorer i Visual Studio eller från terminalen i repositoryts rotmapp:

```bash
dotnet test SnookerTournamentAPI.UnitTests/SnookerTournamentAPI.UnitTests.csproj
dotnet test SnookerTournamentAPI.IntegrationTests/SnookerTournamentAPI.IntegrationTests.csproj
```

### Testresultat

| Testtyp | Antal testfall | Godkända | Underkända |
|---|---:|---:|---:|
| Enhetstester | 25 | 25 | 0 |
| Integrationstester | 14 | 14 | 0 |
| **Totalt** | **39** | **39** | **0** |

Samtliga krav har bedömts som godkända baserat på genomförda tester.

## Dokumentation

Följande dokument har tagits fram som en del av examinationsuppgiften:

- [Testplan (engelska)](SnookerTournamentAPI/Documents/TestPlan.md)
- [Acceptansbedömning](SnookerTournamentAPI/Documents/AcceptanceAssessment.md)
- [Felrapport](SnookerTournamentAPI/Documents/BugReport.md)

## Författare

Dannell Bayer

Systemutvecklare .NET – YH Akademin

December 2026