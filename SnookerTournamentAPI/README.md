# Snooker Tournament API

ASP.NET Core Web API (.NET 8) för att hantera spelare, snookerturneringar och tävlingsanmälningar.
Projektet är grunden för den individuella examinationen i Testdriven utveckling och innehåller både
applikationskod och automatiserade tester på enhets- och integrationsnivå.

## Tekniker

- ASP.NET Core Web API (.NET 8)
- Entity Framework Core 8 med SQL Server
- Code First och migrations
- Dependency Injection
- xUnit och Moq (enhetstester)
- WebApplicationFactory och SQLite in-memory (integrationstester)
- Swagger för manuell API-testning

## Förutsättningar

- .NET 8 SDK
- Visual Studio 2022 (17.13 eller senare, för `.slnx`)
- En lokalt installerad och startad SQL Server som kan nås via `localhost`

## Kom igång

1. Klona repositoryt.

2. Öppna `SnookerTournamentAPI.slnx` i Visual Studio.

3. Kontrollera anslutningssträngen i `SnookerTournamentAPI/appsettings.json`:

   ```
   Server=localhost;Database=SnookerMatchDb;Trusted_Connection=True;TrustServerCertificate=true;MultipleActiveResultSets=true
   ```

4. Starta **SnookerTournamentAPI**. Vid uppstart kör `DataInitializer` `MigrateAsync()`, som skapar
   databasen om den saknas och applicerar migrationer. Därefter läggs startdata in om respektive
   tabell är tom.

5. Öppna Swagger på `http://localhost:5233/swagger` (http-profilen) eller
   `https://localhost:7146/swagger` (https-profilen).

## Köra testerna

Kör samtliga tester från solutionens rot.

Kör ett enskilt testprojekt.

I Visual Studio: **Test → Test Explorer**, klicka på play-knappen.

### Testprojekten

| Projekt | Innehåll | Beroenden |
|---|---|---|
| `SnookerTournamentAPI.UnitTests` | Affärslogik i service-lagret | xUnit, Moq |
| `SnookerTournamentAPI.IntegrationTests` | API:t genom HTTP, controller → service → EF Core → databas | xUnit, `Microsoft.AspNetCore.Mvc.Testing`, `Microsoft.EntityFrameworkCore.Sqlite` |

Integrationstesterna använder en isolerad SQLite-databas i minnet och rör **aldrig** `SnookerMatchDb`.
Testklasserna körs i miljön `"Testing"`, där `DataInitializer` hoppas över, och databasen återställs
före varje test. Testerna skapar all sin egen testdata och kan köras upprepade gånger, i valfri
ordning, med samma resultat.

## API-endpoints

| Metod | Endpoint | Beskrivning |
|---|---|---|
| GET | `/api/players` | Hämta alla spelare |
| GET | `/api/players/{id}` | Hämta spelare med id |
| POST | `/api/players` | Registrera spelare |
| GET | `/api/tournaments` | Hämta turneringar |
| GET | `/api/tournaments/{id}` | Hämta turnering med id |
| POST | `/api/tournaments/{id}/registrations` | Anmäl en spelare till turneringen |
| GET | `/api/tournaments/{id}/players` | Hämta turneringens deltagare |
| POST | `/api/tournaments/{id}/draw` | Lotta deltagare till matcher |

Vid anmälan tar `POST /api/tournaments/{id}/registrations` emot ett **heltal** (`playerId`) som JSON
i request body, till exempel `1` – inte ett objekt som `{ "playerId": 1 }`.

## Statuskoder

| Kod | Betydelse |
|---|---|
| 200 OK | Anropet lyckades |
| 201 Created | Spelaren skapades |
| 400 Bad Request | Lottning nekad – färre än 8 spelare eller ojämnt antal |
| 404 Not Found | Spelaren eller turneringen finns inte |
| 409 Conflict | Dubblett av e-postadress, dubbelanmälan eller full turnering |

## Affärsregler

- En spelare måste innehålla Id, FirstName, LastName och Email.
- Två spelare får inte registreras med samma e-postadress (KRAV-01).
- Endast en registrerad spelare får anmälas till en turnering (KRAV-03).
- Samma spelare får endast anmälas en gång till samma turnering (KRAV-04).
- En turnering får innehålla maximalt 16 spelare (KRAV-05).
- Lottning kräver minst 8 spelare och ett jämnt antal deltagare. Spelarna slumpas och paras ihop
  två och två, och varje spelare förekommer exakt en gång (KRAV-07).
- När en spelare anmälts framgångsrikt skickas en bekräftelse via `INotificationService`
  (KRAV-VG01). Implementationen är en platshållare och skickar ingen verklig notifiering.