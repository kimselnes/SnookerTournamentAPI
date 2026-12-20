using SnookerTournamentAPI.Models;
using System.Drawing;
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

    }
}
