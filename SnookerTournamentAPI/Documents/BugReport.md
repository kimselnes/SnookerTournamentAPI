# Felrapport – Snooker Tournament API

**Rapportör:** Kim Selnes
**Datum:** 2026-12-18
**Projekt:** Snooker Tournament API (ASP.NET Core Web API, .NET 8)
**Antal fel:** 4 (samtliga åtgärdade)

---

## FEL-01 – Dubblett av e-postadress ger 500 Internal Server Error i stället för 409 Conflict

| Fält | Innehåll |
|---|---|
| **Titel** | Dubblett av e-postadress ger 500 Internal Server Error i stället för 409 Conflict |
| **Krav som påverkas** | KRAV-01 – Två spelare får inte registreras med samma e-postadress |
| **Severity** | Medel – kravet fungerar, men svaret är obegripligt för klienten |
| **Priority** | Hög – ett 500-svar med full stacktrace läcker intern information |
| **Status** | Åtgärdad |

### Beskrivning

När en spelare registreras med en e-postadress som redan finns i databasen kastar
`PlayerService.CreateAsync` ett `InvalidOperationException`. Undantaget fångades
inte i `PlayersController.Create`, utan fick bubbla ut i ASP.NET:s pipeline och
resulterade i ett 500-svar med fullständig stacktrace i stället för ett 409
Conflict med ett förklarande meddelande.

Felet upptäcktes genom manuell testning i Swagger. Enhetstesterna för
`PlayerService` var gröna hela tiden, eftersom de verifierar att undantaget kastas
och att `AddAsync` inte anropas — inte vad API:t svarar.

### Förutsättningar

- Applikationen körs med utvecklingsprofilen.
- Databasen `SnookerMatchDb` är skapad och innehåller minst en spelare.
- Swagger är öppen på `https://localhost:7146/swagger`.

### Steg för att återskapa

1. Öppna Swagger och expandera `POST /api/players`.
2. Klicka på **Try it out**.
3. Ange en spelare vars e-postadress redan finns i databasen, till exempel:

   ```json
   {
     "firstName": "Test",
     "lastName": "Testsson",
     "email": "ronnie@example.com"
   }
   ```

4. Klicka på **Execute**.

### Förväntat resultat

HTTP 409 Conflict med ett förklarande meddelande, till exempel
`"En spelare med e-postadressen ronnie@example.com finns redan."`
Ingen ny spelare skapas.

### Faktiskt resultat

HTTP 500 Internal Server Error med följande felmeddelande och stacktrace:

```
System.InvalidOperationException: En spelare med e-postadressen ronnie@example.com finns redan.
   at SnookerTournamentAPI.Services.PlayerService.CreateAsync(Player player) in ...\Services\PlayerService.cs:line 35
   at SnookerTournamentAPI.Controllers.PlayersController.Create(Player player) in ...\Controllers\PlayersController.cs:line 40
   at Microsoft.AspNetCore.Mvc.Infrastructure.ActionMethodExecutor.TaskOfIActionResultExecutor.Execute(...)
   at Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker.<InvokeActionMethodAsync>g__Awaited|12_0(...)
   ...
```

Spelaren skapades inte, men klienten fick ett serverfel och en stacktrace som
avslöjar interna filsökvägar.

### Miljö

- Operativsystem: Windows
- .NET 8, ASP.NET Core Web API
- Databas: SQL Server, `SnookerMatchDb` på `localhost`
- Kört via Swagger i utvecklingsläge (Development), där
  `DeveloperExceptionPageMiddleware` visar hela stacktracen

### Orsak

`PlayersController.Create` anropade `_playerService.CreateAsync(player)` och
returnerade `CreatedAtAction` villkorslöst. Ingen hantering av det undantag som
affärslogiken medvetet kastar vid dubblett fanns i controllern.

### Åtgärd

`PlayersController.Create` fångar nu undantaget och översätter det till rätt
statuskod, enligt samma mönster som `TournamentsController` redan använde för
`RegistrationResult`:

```csharp
try
{
    var createdPlayer = await _playerService.CreateAsync(player);
    return CreatedAtAction(nameof(GetById), new { id = createdPlayer.Id }, createdPlayer);
}
catch (InvalidOperationException ex)
{
    return Conflict(ex.Message);
}
```

### Verifiering

Efter åtgärden svarar `POST /api/players` med 409 Conflict och ett läsbart
meddelande. Manuellt verifierat i Swagger, och regressionstestet
`CreatePlayer_ValidPlayer_ReturnsCreatedPlayerWhichPersisted` samt
`CreateAsync_DuplicateEmail_ThrowsInvalidOperationException` passerar.

### Bedömningsfrågor

| Fråga | Svar |
|---|---|
| Vad är felet? | Ett affärsregelfel som nekades korrekt i service-lagret, men som saknade översättning till HTTP i controller-lagret. Resultatet blev 500 i stället för 409. |
| Vilket krav påverkas? | KRAV-01. Användaren kan inte avgöra varför registreringen misslyckades, men själva regeln fungerar. |
| Hur allvarligt är det? | Medelhög. Ingen data förloras och ingen otillåten registrering sker, men ett 500-svar är vilseledande för klienten och stacktracen läcker intern information. |
| Bör systemet godkännas innan felet är löst? | Nej. Ett krav som resulterar i ett serverfel kan inte bedömas som uppfyllt, eftersom klienten inte kan skilja ett affärsregelfel från ett internt fel. |

---