# Test Plan – Snooker Tournament API

**Course:** Testdriven utveckling (20 YHP) – Systemutvecklare .NET, Systementor AB
**Test object:** Snooker Tournament API – ASP.NET Core Web API (.NET 8)
**Version:** 1.0

---

## 1. Purpose and scope

The purpose of this test plan is to describe how the Snooker Tournament API is
verified against the requirements KRAV-01 to KRAV-07 and KRAV-VG01, and to define
when the system can be considered approved.

The scope covers:

- the functionality already present in the base project (player registration,
  retrieval of players, tournament registration and retrieval of participants),
- the business rules implemented as part of this examination (unique email
  addresses, prevention of duplicate registrations, the maximum of 16
  participants, the draw, and the registration confirmation notification),
- both existing and new functionality, verified at unit and integration level.

Out of scope: frontend or user interface, authentication and authorisation,
performance and load testing, and manual exploratory testing.

---

## 2. Test objects

| Object | Type | Tested at |
|---|---|---|
| `Player`, `Tournament`, `TournamentRegistration`, `Match` | Models | Integration |
| `PlayersController`, `TournamentsController` | Controllers | Integration |
| `PlayerService`, `TournamentService` | Services | Unit |
| `PlayerRepository`, `TournamentRepository` | Repositories | Integration (indirectly) |
| `DrawGenerator` | Business logic | Unit |
| `INotificationService` / `EmailNotificationService` | External dependency | Unit (mocked), Integration (fake) |
| `ApplicationDbContext` | Data access | Integration |

---

## 3. Test levels

Two levels are used, following the test pyramid. Business rules are verified at
unit level; the cooperation between layers and the HTTP contract are verified at
integration level.

| Level | Project | What it verifies | Dependencies |
|---|---|---|---|
| Unit | `SnookerTournamentAPI.UnitTests` | Business logic in the service layer: decisions, return values and side effects | Repositories and services replaced by mocks (Moq) |
| Integration | `SnookerTournamentAPI.IntegrationTests` | Routing, dependency injection, EF Core, database operations, serialisation and HTTP status codes | `WebApplicationFactory<Program>` + `HttpClient` against SQLite in-memory |

Two levels of test design are used:

- **Black-box** for the integration tests: the tests are designed from the
  requirements, the input and the expected output, without knowledge of the
  implementation. All API tests call the endpoints over HTTP.
- **White-box** for parts of the unit tests: the tests are designed with
  knowledge of the code, for example by mocking a specific repository method to
  force a particular branch.

---

## 4. Test environment

| Component | Unit tests | Integration tests |
|---|---|---|
| Framework | xUnit | xUnit |
| Test doubles | Moq (mock) | `TestNotificationService` (fake) |
| Host | Not applicable | `WebApplicationFactory<Program>` + `HttpClient` |
| Database | None | SQLite in-memory (`DataSource=:memory:`) |
| Environment | Default | `"Testing"` |

The integration tests use a custom `TestWebApplicationFactory` that:

1. removes the SQL Server configuration registered in `Program.cs`,
2. registers `ApplicationDbContext` again, using SQLite in-memory,
3. replaces `INotificationService` with an observable test implementation,
4. creates the schema with `EnsureCreated()`.

**Isolated test database.** The production and development database
`SnookerMatchDb` is never used by any automated test. The test database lives in
the process memory and is discarded when the test run ends.

**Application startup in the test environment.** `Program.Main` normally runs
`DataInitializer`, which applies migrations and seeds nine players and one
tournament. In the environment `"Testing"` this step is skipped, and the test
factory creates the schema itself. `ResetDatabase()` is called in the test class
constructor, so every test starts from an empty database and none of the tests
depend on seed data.

---

## 5. Test cases

The table below shows a representative selection of the test cases; the complete
automated suite contains 33 test methods, which run as 41 test cases (three of
the methods are `[Theory]` methods running with several `[InlineData]` values).
Every test case is implemented as an automated test and is traceable to a
requirement.

| ID | Requirement | Level | Precondition | Steps | Expected result |
|---|---|---|---|---|---|
| TC-01 | KRAV-01 | Unit | A player with the email `test@example.com` exists | Call `CreateAsync` with a player using the same email | `InvalidOperationException` is thrown; `AddAsync` is never called |
| TC-02 | KRAV-01 | Unit | No player with the email exists | Call `CreateAsync` with a new player | The player object is returned; `AddAsync` is called once |
| TC-03 | KRAV-01 | Integration | Database is empty | `POST /api/players` with a valid player, then `GET /api/players/{id}` | 201 Created with `Id > 0`; 200 OK when read back with the same id |
| TC-04 | KRAV-01 | Integration | A player is already registered | `POST /api/players` with the same email address | 409 Conflict; no second player is created |
| TC-05 | KRAV-02 | Integration | A player has been created | `GET /api/players` | 200 OK; the created player is present in the list |
| TC-06 | KRAV-02 | Integration | Database is empty | `GET /api/players/9999` | 404 Not Found |
| TC-07 | KRAV-03 | Unit | The tournament does not exist | Call `RegisterPlayerAsync` | `TournamentNotFound`; no registration is created |
| TC-08 | KRAV-03 | Unit | The player does not exist | Call `RegisterPlayerAsync` | `PlayerNotFound`; no registration is created |
| TC-09 | KRAV-03 | Integration | A player is registered and a tournament exists | `POST /api/tournaments/{id}/registrations` with the player's id, then `GET /api/tournaments/{id}/players` | 200 OK; the player appears in the participant list |
| TC-10 | KRAV-03 | Integration | A tournament exists | `POST /api/tournaments/{id}/registrations` with the id 99999 | 404 Not Found; the participant list is empty |
| TC-11 | KRAV-04 | Unit | The player is already registered | Call `RegisterPlayerAsync` | `AlreadyRegistered`; `AddRegistrationAsync` is never called |
| TC-12 | KRAV-04 | Integration | The player is registered once | Register the same player a second time | 409 Conflict; the participant list contains exactly one player |
| TC-13 | KRAV-05 | Unit | 0, 15, 16 or 17 players are registered | Call `RegisterPlayerAsync` | `Success` for 0 and 15; `TournamentFull` for 16 and 17 |
| TC-14 | KRAV-05 | Integration | 16 players are registered | Register a 17th player | 409 Conflict; the participant list still contains exactly 16 players |
| TC-15 | KRAV-06 | Integration | Two tournaments exist, one player registered in each | `GET /api/tournaments/{id}/players` for both | 200 OK; each list contains exactly its own player, and the other player's id is absent |
| TC-16 | KRAV-06 | Integration | A tournament exists with no registrations | `GET /api/tournaments/{id}/players` | 200 OK; an empty list |
| TC-17 | KRAV-07 | Unit | 7 players, 9 players, 8 players or 16 players, respectively | Call `GenerateMatches` | `InvalidOperationException` for 7 (fewer than 8) and 9 (odd number); 4 matches for 8 players and 8 matches for 16, with each player appearing exactly once |
| TC-18 | KRAV-07 | Unit | Two generators with different seeds | Call `GenerateMatches` with the same player list | The two pairings differ, proving the shuffling is applied |
| TC-19 | KRAV-07 | Integration | 8 players are registered in a tournament | `POST /api/tournaments/{id}/draw` | 200 OK; 4 matches; each of the 8 players appears exactly once |
| TC-20 | KRAV-07 | Integration | 7 players are registered in a tournament | `POST /api/tournaments/{id}/draw` | 400 Bad Request |
| TC-21 | KRAV-07 | Integration | No tournament with the id exists | `POST /api/tournaments/9999/draw` | 404 Not Found |
| TC-22 | KRAV-VG01 | Unit | A registration succeeds | Call `RegisterPlayerAsync` | `SendRegistrationConfirmationAsync` is called exactly once |
| TC-23 | KRAV-VG01 | Unit | The tournament is unknown, the player is unknown, the player is already registered, or the tournament is full | Call `RegisterPlayerAsync` | The expected `RegistrationResult` is returned and `SendRegistrationConfirmationAsync` is never called |
| TC-24 | KRAV-VG01 | Integration | A player is registered and a tournament exists | Register the player, then inspect the test notification service | 200 OK; the player is present in the notification service's recorded list |

**Test design techniques applied.** The boundaries in KRAV-05 (maximum 16
participants) and KRAV-07 (minimum 8 participants and an even number) were chosen
using **Boundary Value Analysis** – the values 15, 16 and 17, and 7, 8 and 9,
sit on and just outside the limits. **Equivalence Partitioning** was used to
divide the input into classes that are expected to behave the same way: for
KRAV-05, "room available" (0–15) against "tournament full" (16 and above); for
KRAV-07, "too few", "valid" and "odd number".

---

## 6. Test data

All test data is created by the tests themselves. Each test creates the players,
tournaments and registrations it needs, and the database is reset before every
test.

Players created by the tests use distinct email addresses so that failures are easy to identify. No test uses a
value that could collide with another test's data.

Tournaments are created directly through `ApplicationDbContext` in the test
factory, because the API does not expose an endpoint for creating tournaments.

---

## 7. Risks

| Risk | Impact | Mitigation |
|---|---|---|
| **Data seeding runs in the test environment.** `DataInitializer` runs on application startup and would populate the test database with nine players and one tournament. | Tests would pass for the wrong reason, or fail unpredictably depending on what they read back. | The application is started in the environment `"Testing"`, where `DataInitializer` is skipped, and `ResetDatabase()` runs before every test. |
| **SQLite in-memory is not SQL Server.** The test database is a real relational database, but a different engine. A migration or query that works against SQLite may behave differently against SQL Server. | Integration tests could pass while the real database fails, particularly regarding migrations and collation. | Tests exercise the schema via `EnsureCreated()` rather than migrations. The difference is documented as a known limitation; the application is verified manually against SQL Server through Swagger. |
| **Case sensitivity of email addresses.** `EmailExistsAsync` compares with `p.Email == email`, which is case sensitive. In SQL Server the outcome also depends on the database collation. | `ronnie@example.com` and `Ronnie@Example.com` could be accepted as two different players. | Documented as a known defect in the bug report. Not covered by KRAV-01, which only regulates duplicates. Mocked unit tests cannot detect the behaviour. |
| **Non-deterministic draw.** A randomly shuffled draw could make tests fail intermittently (flaky tests). | Unreliable test results; the team loses confidence in the suite. | The random source is injected into `DrawGenerator` through its constructor. Tests use a seeded `Random`, and the shuffling is verified by comparing two seeds. |
| **Concurrency on the registration limit.** The maximum of 16 is enforced in `RegisterPlayerAsync`, not by a database constraint. Two simultaneous requests could both pass the check. | A tournament could in theory receive more than 16 registrations. | Not regulated by the requirements. Documented as a known limitation; a unique index on `(TournamentId, PlayerId)` would be the database-level mitigation. |

---

## 8. Acceptance criteria

The system is accepted when:

- every requirement KRAV-01 to KRAV-07, and KRAV-VG01 for the higher grade, is
  verified by at least one automated test at the appropriate level,
- the test verifies both successful and rejected calls and, where relevant,
  that no unintended data was persisted,
- the API returns the expected HTTP status codes (200, 201, 400, 404, 409),
- no known defect affecting a requirement remains.

---

## 9. Exit criteria

Testing is considered complete when:

- all planned test cases have been executed and pass,
- `dotnet test` runs the full suite green, repeatedly and in any order,
- the integration tests use an isolated test database and never touch
  `SnookerMatchDb`,
- the application can be started and the database created and migrated
  automatically, without any code being changed,
- the test results have been documented, and the acceptance assessment has been
  carried out per requirement.

---

## 10. Test analysis – KRAV-VG01

This section answers the five questions the assignment poses for the higher
grade.

**Which test cases did I identify for KRAV-VG01?**

The requirement states that a confirmation must be sent when a player has been
successfully registered for a tournament. `RegisterPlayerAsync` has five possible
outcomes, and the notification must occur in exactly one of them. All five are
therefore covered by a single `[Theory]` method,
`RegisterPlayerAsync_NotificationSentOnlyOnSuccessfulRegistration`, with one
`[InlineData]` per outcome:

| Outcome | Notification expected |
|---|---|
| `Success` | Exactly once |
| `AlreadyRegistered` | Never |
| `TournamentFull` | Never |
| `PlayerNotFound` | Never |
| `TournamentNotFound` | Never |

In addition there is a separate unit test for the successful case,
`RegisterPlayerAsync_SuccessfulRegistration_SendsNotificationOnce`, and an
integration test, `RegisterPlayer_WithNotificationServiceInChain_ReturnsOk`.

**Why is `INotificationService` mocked in the unit tests?**

Without the mock, every unit test would invoke the real notification service.
That makes the test depend on something outside the code under test and breaks
the FIRST principles – in particular *Fast* and *Repeatable*. The mock also gives
control over the number of calls, which is the behaviour the requirement actually
describes. Note what the mock does *not* verify: it does not check whether a real
confirmation arrived. It verifies that `TournamentService` asked its notification
service to send it, which is the responsibility of that service.

**What did I choose to verify at unit level?**

That the correct `RegistrationResult` is returned in all five outcomes, and that
the notification call occurs exactly once for `Success` and never for the four
rejected outcomes. The result is asserted in the same test as the call
verification, so a green `Times.Never` cannot be caused by the method aborting
early rather than by the check rejecting the registration.

**What did I choose to verify at integration level?**

That the call reaches `INotificationService` through the whole chain – controller,
service, dependency injection and the call itself. The test uses a *fake*,
`TestNotificationService`, registered in `TestWebApplicationFactory`, which
records registered players in a list. The reason for replacing the implementation
is that `EmailNotificationService` deliberately sends nothing and therefore
leaves no trace to verify.

**Why did I make these choices?**

The number of calls per outcome requires a mock and belongs to the unit level; a
list recorded during an integration test can never match `Times.Never` or
`Times.Once` with the same precision. That the dependency is correctly registered
and wired into the real chain can only be verified over HTTP – and that is
precisely the kind of fault, a missing dependency injection registration, that was
found and documented in the bug report during this work.

**How is the solution designed so that no real notification needs to be sent?**

Through the interface contract. `TournamentService` depends on
`INotificationService`, not on a concrete class. The implementation is injected
through dependency injection and can therefore be replaced – by a mock in the unit
tests and by a fake in the test factory – without a single line of
`TournamentService` being changed. The class no longer decides for itself which
implementation it must use; it can be given different ones.
