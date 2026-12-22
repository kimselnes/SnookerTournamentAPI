using SnookerTournamentAPI.Models;
using System.Net;
using System.Net.Http.Json;

namespace SnookerTournamentAPI.IntegrationTests.Controllers
{
    public class TournamentsApiTests : IClassFixture<TestWebApplicationFactory>
    {
        private readonly TestWebApplicationFactory _factory;
        private readonly HttpClient _client;

        public TournamentsApiTests(TestWebApplicationFactory factory)
        {
            _factory = factory;
            _factory.ResetDatabase();
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetPlayers_TwoRegisteredPlayers_ReturnsBothPlayers()
        {
            var tournamentId = _factory.CreateTournament();

            var newPlayer1 = new Player
            {
                FirstName = "Ronnie",
                LastName = "O'Sullivan",
                Email = "ronnie@example.com"
            };
            var createPlayer1Response = await _client.PostAsJsonAsync("/api/players", newPlayer1);
            var createdPlayer1 = await createPlayer1Response.Content.ReadFromJsonAsync<Player>();
            await _client.PostAsJsonAsync($"/api/tournaments/{tournamentId}/registrations", createdPlayer1!.Id);

            var newPlayer2 = new Player
            {
                FirstName = "Judd",
                LastName = "Trump",
                Email = "judd@example.com"
            };
            var createPlayer2Response = await _client.PostAsJsonAsync("/api/players", newPlayer2);
            var createdPlayer2 = await createPlayer2Response.Content.ReadFromJsonAsync<Player>();
            await _client.PostAsJsonAsync($"/api/tournaments/{tournamentId}/registrations", createdPlayer2!.Id);


            var getResponse = await _client.GetAsync($"/api/tournaments/{tournamentId}/players");
            var players = await getResponse.Content.ReadFromJsonAsync<List<Player>>();


            Assert.Contains(players!, p => p.Id == createdPlayer1.Id);
            Assert.Contains(players!, p => p.Id == createdPlayer2.Id);
        }

        [Fact]
        public async Task GetPlayers_TwoTournaments_EachReturnsOnePlayer()
        {
            var tournamentId1 = _factory.CreateTournament();
            var tournamentId2 = _factory.CreateTournament();

            var newPlayer1 = new Player
            {
                FirstName = "Mark",
                LastName = "Selby",
                Email = "selby@example.com"
            };
            var createPlayer1Response = await _client.PostAsJsonAsync("/api/players", newPlayer1);
            var createdPlayer1 = await createPlayer1Response.Content.ReadFromJsonAsync<Player>();
            await _client.PostAsJsonAsync($"/api/tournaments/{tournamentId1}/registrations", createdPlayer1!.Id);

            var newPlayer2 = new Player
            {
                FirstName = "Neil",
                LastName = "Robertson",
                Email = "neil@example.com"
            };
            var createPlayer2Response = await _client.PostAsJsonAsync("/api/players", newPlayer2);
            var createdPlayer2 = await createPlayer2Response.Content.ReadFromJsonAsync<Player>();
            await _client.PostAsJsonAsync($"/api/tournaments/{tournamentId2}/registrations", createdPlayer2!.Id);


            var getResponse1 = await _client.GetAsync($"/api/tournaments/{tournamentId1}/players");
            var players1 = await getResponse1.Content.ReadFromJsonAsync<List<Player>>();

            var getResponse2 = await _client.GetAsync($"/api/tournaments/{tournamentId2}/players");
            var players2 = await getResponse2.Content.ReadFromJsonAsync<List<Player>>();


            Assert.Contains(players1!, p => p.Id == createdPlayer1.Id);
            Assert.Contains(players2!, p => p.Id == createdPlayer2.Id);
            Assert.DoesNotContain(players1!, p => p.Id == createdPlayer2.Id);
            Assert.DoesNotContain(players2!, p => p.Id == createdPlayer1.Id);
            Assert.Single(players1!);
            Assert.Single(players2!);
        }

        [Fact]
        public async Task GetPlayers_EmptyTournament_ReturnsOkAndEmptyList()
        {
            var tournamentId = _factory.CreateTournament();


            var getResponse = await _client.GetAsync($"/api/tournaments/{tournamentId}/players");
            var players = await getResponse.Content.ReadFromJsonAsync<List<Player>>();


            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
            Assert.Empty(players!);
        }

        [Fact]
        public async Task DrawMatches_EightPlayers_ReturnsOk()
        {
            var tournamentId = _factory.CreateTournament();

            for (int i = 0; i < 8; i++)
            {
                var newPlayer = new Player
                {
                    FirstName = $"Player{i}",
                    LastName = "Test",
                    Email = $"player{i}@test.se"
                };

                var createPlayerResponse = await _client.PostAsJsonAsync("/api/players", newPlayer);
                var createdPlayer = await createPlayerResponse.Content.ReadFromJsonAsync<Player>();

                await _client.PostAsJsonAsync(
                $"/api/tournaments/{tournamentId}/registrations", createdPlayer!.Id);
            }


            var postResponse = await _client.PostAsync(
                $"/api/tournaments/{tournamentId}/draw", null);


            Assert.Equal(HttpStatusCode.OK, postResponse.StatusCode);

            var matches = await postResponse.Content.ReadFromJsonAsync<List<Match>>();
            Assert.Equal(4, matches!.Count);

            var idsInDraw = matches
                .SelectMany(m => new[] { m.Player1Id, m.Player2Id })
                .ToList();
            Assert.Equal(8, idsInDraw.Distinct().Count());
        }

        [Fact]
        public async Task DrawMatches_SevenPlayers_ReturnsBadRequest()
        {
            var tournamentId = _factory.CreateTournament();

            for (int i = 0; i < 7; i++)
            {
                var newPlayer = new Player
                {
                    FirstName = $"Player{i}",
                    LastName = "Test",
                    Email = $"player{i}@test.se"
                };

                var createPlayerResponse = await _client.PostAsJsonAsync("/api/players", newPlayer);
                var createdPlayer = await createPlayerResponse.Content.ReadFromJsonAsync<Player>();

                await _client.PostAsJsonAsync(
                $"/api/tournaments/{tournamentId}/registrations", createdPlayer!.Id);                                
            }


            var postResponse = await _client.PostAsync(
                $"/api/tournaments/{tournamentId}/draw", null);


            Assert.Equal(HttpStatusCode.BadRequest, postResponse.StatusCode);
        }

        [Fact]
        public async Task DrawMatches_UnknownId_ReturnsNotFound()
        {
            var tournamentId = 9999;


            var postResponse = await _client.PostAsync(
                $"/api/tournaments/{tournamentId}/draw", null);


            Assert.Equal(HttpStatusCode.NotFound, postResponse.StatusCode);
        }

        [Fact]
        public async Task GetAll_TournamentExists_ReturnsOk()
        {
            var tournamentId = _factory.CreateTournament();


            var getResponse = await _client.GetAsync(
                $"/api/tournaments/");


            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

            var tournaments = await getResponse.Content.ReadFromJsonAsync<List<Tournament>>();
            Assert.Contains(tournaments!, t => t.Id == tournamentId);
        }

        [Fact]
        public async Task GetById_KnownId_ReturnsOk()
        {
            var tournamentId = _factory.CreateTournament();


            var getResponse = await _client.GetAsync(
                $"/api/tournaments/{tournamentId}");
                

            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);            
        }

        [Fact]
        public async Task GetById_UnknownId_ReturnsNotFound()
        {
            var tournamentId = 9999;


            var getResponse = await _client.GetAsync(
                $"/api/tournaments/{tournamentId}");


            Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        }

    }
}
