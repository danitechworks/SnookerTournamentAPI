# Felrapport – Snooker Tournament API

**Författare:** Dannell Bayer  
**Datum:** 2026-12-03  
**Fel-ID:** BUG-1  
**Relaterat krav:** KRAV-01  
**Test-ID:** IT-007  
**Status:** Åtgärdad  
**Åtgärdsdatum:** 2026-12-04

## 1. Titel

Registrering av en spelare med angivet ID ger HTTP 500

## 2. Beskrivning

När klienten skickar med ett ID vid registrering av en ny spelare försöker API:et spara spelaren med det angivna ID:t. SQL Server avvisar värdet eftersom spelarens ID genereras av databasen. Registreringen misslyckas och API:et returnerar HTTP 500 Internal Server Error.

## 3. Steg för att återskapa felet

1. Starta Snooker Tournament API med SQL Server och öppna Swagger UI.
2. Välj `POST /api/Players`, klicka på **Try it out** och ange följande JSON:

   ```json
   {
     "id": 999,
     "firstName": "Test",
     "lastName": "Player",
     "email": "test@example.com"
   }
   ```

3. Klicka på **Execute** och kontrollera att svaret är HTTP 500 Internal Server Error.

## 4. Förväntat beteende

API:et ska ignorera det angivna värdet `"id": 999`, skapa spelaren med ett ID som genereras av databasen och svara med HTTP 201 Created.

## 5. Faktiskt beteende

När klienten skickar `"id": 999` till `POST /api/Players` försöker API:et spara spelaren med det angivna ID:t. SQL Server avvisar det explicita värdet för identitetskolumnen i tabellen `Players`.

Spelaren skapas därför inte, och API:et svarar med HTTP 500 Internal Server Error.

### Skärmbilder före åtgärd

**Swagger UI – HTTP 500 Internal Server Error**

![Swagger före åtgärd](images/bug1before.png)

**Integrationstest IT-007 – misslyckat test (RED)**

![Integrationstest före åtgärd](images/bug1before2.png)

## 6. Relevant systeminformation

| Komponent | Information |
|---|---|
| Operativsystem | Windows 11 |
| Utvecklingsmiljö | Visual Studio 2022 |
| Ramverk | ASP.NET Core / .NET 8.0 |
| ORM | Entity Framework Core |
| Databas | SQL Server (manuell verifiering i Swagger UI), SQLite in-memory (integrationstest IT-007) |
| Testverktyg | Swagger UI, xUnit, WebApplicationFactory |
| API-endpoint | POST /api/Players |

## 7. Åtgärd

Felet åtgärdades genom att införa en DTO (`CreatePlayerRequestDTO`) för registrering av nya spelare. DTO:n innehåller endast de egenskaper som klienten ska kunna ange:

- FirstName
- LastName
- Email

POST-metoden i `PlayersController` ändrades så att den tar emot DTO:n i stället för en `Player`-modell direkt.

Egenskaperna från DTO:n mappas till ett nytt `Player`-objekt innan det skickas vidare till `PlayerService`.

Eftersom DTO:n inte innehåller någon ID-egenskap ignoreras det ID som klienten eventuellt skickar med. Databasen ansvarar därmed för att generera spelarens ID.

Åtgärden förhindrar även att klienten kan ange ett ID genom överpostning (overposting).

## 8. Verifiering

Ett automatiserat integrationstest (IT-007) skapades före implementationen av åtgärden för att reproducera felet.

Efter åtgärden kördes samma integrationstest igen. Åtgärden verifierades även manuellt i Swagger UI genom att skicka en ny begäran med samma klientangivna ID (999) och en annan e-postadress. API:et svarade med HTTP 201 Created och returnerade det databasgenererade ID: 11 som användes för att återskapa det ursprungliga felet.

### Testresultat

| Test | Före åtgärd | Efter åtgärd |
|---|---|---|
| Swagger UI | HTTP 500 Internal Server Error | HTTP 201 Created |
| Integrationstest IT-007 | Misslyckat (RED) | Godkänt (GREEN) |
| Generering av ID | Registreringen misslyckas | ID genereras av databasen |

### Skärmbilder efter åtgärd

**Swagger UI – HTTP 201 Created med databasgenererat ID**

![Swagger efter åtgärd](images/bug1after.png)

**Integrationstest IT-007 – godkänt test (GREEN)**

![Integrationstest efter åtgärd](images/bug1after2.png)

### Slutsats

Felet har åtgärdats och verifierats genom både manuell testning och automatiserad integrationstestning. API:et ignorerar klientens angivna ID och registrerar spelaren med ett ID som genereras av databasen.

Integrationstest IT-007 fungerar även som ett regressionstest för att säkerställa att felet inte återintroduceras vid framtida ändringar.