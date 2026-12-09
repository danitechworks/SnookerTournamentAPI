
# Acceptansbedömning – Snooker Tournament API

**Författare:** Dannell Bayer
**Datum:** 2026-12-09

## 1. Syfte

Syftet med acceptansbedömningen är att utvärdera om Snooker Tournament API uppfyller de krav som anges i kravspecifikationen. Bedömningen baseras på resultaten från genomförda enhetstester och integrationstester.

## 2. Bedömningskriterier

Varje krav bedöms enligt följande:

- **Godkänt:** Kravet är uppfyllt och verifierat genom testning.
- **Ej godkänt:** Kravet är inte helt uppfyllt.
- **Ej bedömt:** Testning och bedömning har ännu inte genomförts.

## 3. Kravuppfyllelse

| Krav | Beskrivning | Resultat | Test-ID | Kommentar |
|---|---|---|---|---|
| KRAV-01 | Registrera spelare | Godkänt | UT-001–UT-005, IT-003, IT-007, IT-008 | Spelare kan registreras och sparas i databasen. Dubbletter av e-postadresser och saknade obligatoriska uppgifter nekas. IT-007 verifierar att ID genereras av databasen samt åtgärden för [BUG-1](BugReport.md). |
| KRAV-02 | Visa spelare | Godkänt | UT-006–UT-008, IT-001, IT-002 | Samtliga registrerade spelare kan hämtas och en specifik spelare kan hämtas utifrån ID. Ett obefintligt ID returnerar null i servicelagret. Integrationstesterna verifierar att API:et returnerar korrekt spelarinformation samt en tom lista när databasen saknar spelare. |
| KRAV-03 | Anmälan till turnering | Godkänt | UT-009–UT-011, IT-004–IT-005 | Samtliga enhets- och integrationstester är godkända. Registrerade spelare kan anmälas till befintliga turneringar. Anmälan av oregistrerade spelare eller till obefintliga turneringar nekas. |
| KRAV-04 | Dubbelanmälan | Godkänt | UT-012 | En spelare som redan är anmäld till samma turnering kan inte anmälas igen. |
| KRAV-05 | Maximalt antal deltagare | Godkänt | UT-013–UT-014 | En turnering med 15 anmälda spelare tillåter en 16:e anmälan. När 16 spelare redan är anmälda nekas nästa anmälan. |
| KRAV-06 | Visa deltagare | Godkänt | UT-015–UT-016, IT-004, IT-009 | Deltagarlistan för en befintlig turnering kan hämtas och innehåller de anmälda spelarna. Om turneringen saknas returnerar API:et HTTP 404 Not Found. |
| KRAV-07 | Lottning | Godkänt | UT-017–UT-022, IT-010 | Lottning genomförs vid minst åtta anmälda spelare och jämnt deltagarantal. Spelarna paras ihop två och två och varje spelare förekommer exakt en gång. Vid ogiltigt deltagarantal nekas lottningen och API:et returnerar HTTP 400 Bad Request. |
| KRAV-VG01 | Notifiering vid anmälan | Godkänt | UT-023–UT-025, IT-006 | Vid en lyckad anmälan begärs exakt en bekräftelse för rätt spelare. Vid dubbelanmälan eller när turneringen är full begärs ingen bekräftelse. IT-006 verifierar att en lyckad anmälan via API:et returnerar HTTP 200 OK och att testets notifieringstjänst registrerar exakt en bekräftelse för rätt spelare. |

## 4. Testresultat

| Testtyp | Antal testfall | Godkända | Underkända |
|---|---|---|---|
| Enhetstester | 25 | 25 | 0 |
| Integrationstester | 14 | 14 | 0 |
| Totalt | 39 | 39 | 0 |

## 5. Sammanfattande bedömning

Snooker Tournament API uppfyller samtliga funktionella krav, KRAV-01–KRAV-07 samt KRAV-VG01. Samtliga 39 testfall är godkända, varav 25 enhetstester och 14 integrationstester. Baserat på testresultaten bedöms systemet uppfylla acceptanskriterierna.
