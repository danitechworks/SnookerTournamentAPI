
# Felrapport – Snooker Tournament API

**Författare:** Dannell Bayer
**Datum:**
**Fel-ID:** BUG-1
**Relaterat krav:** KRAV-01
**Test-ID:** 
**Status:** Öppen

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
3. Klicka på **Execute** och kontrollera att svaret är HTTP `500 Internal Server Error`.

## 4. Förväntat beteende
API:et ska ignorera det angivna värdet "id": 999, skapa spelaren med ett ID som genereras av databasen och svara med HTTP 201 Created.

## 5. Faktiskt beteende
När klienten skickar "id": 999 till POST /api/Players försöker API:et spara spelaren med det angivna ID:t. SQL Server avvisar det explicita värdet för identitetskolumnen i tabellen Players. Spelaren skapas därför inte, och API:et svarar med HTTP 500 Internal Server Error.

### Skärmbild före åtgärd

<!-- ![Före åtgärd](images/bug1before.png) -->

## 6. Relevant systeminformation

| Komponent | Information |
|---|---|
| Operativsystem | Windows 11 |
| Utvecklingsmiljö | Visual Studio 2022 |
| Ramverk | ASP.NET Core / .NET 8.0 |
| Databas | SQL Server |
| Testverktyg | Swagger UI |
| API-endpoint | POST /api/Players |

## 7. Åtgärd

## 8. Verifiering

### Testresultat

### Skärmbild efter åtgärd

<!-- ![Efter åtgärd](images/bug2after.png) -->
