using SnookerTournamentAPI.Models;
using System.Net;
using System.Net.Http.Json;

namespace SnookerTournamentAPI.IntegrationTests.Controllers
{
    public class RegistrationsApiTests : IClassFixture<TestWebApplicationFactory>
    {

        private readonly TestWebApplicationFactory _factory;
        private readonly HttpClient _client;

        public RegistrationsApiTests(TestWebApplicationFactory factory)
        {
            _factory = factory;
            _factory.ResetDatabase();
            _client = factory.CreateClient();
        }


        [Fact]
        public async Task RegisterPlayer_RegisteredPlayer_ReturnsOkAndAppearsInPlayerList()
        {
            var newPlayer = new Player
            {
                FirstName = "Ronnie",
                LastName = "O'Sullivan",
                Email = "ronnie@test.se"
            };

            var createPlayerResponse = await _client.PostAsJsonAsync("/api/players", newPlayer);
            var createdPlayer = await createPlayerResponse.Content.ReadFromJsonAsync<Player>();

            var tournamentId = _factory.CreateTournament();


            var postResponse = await _client.PostAsJsonAsync(
                $"/api/tournaments/{tournamentId}/registrations", createdPlayer!.Id);


            Assert.Equal(HttpStatusCode.OK, postResponse.StatusCode);


            var getResponse = await _client.GetAsync($"/api/tournaments/{tournamentId}/players");
            var players = await getResponse.Content.ReadFromJsonAsync<List<Player>>();

            Assert.Contains(players!, p => p.Id == createdPlayer.Id);
        }

        [Fact]
        public async Task RegisterPlayer_NotRegisteredPlayer_ReturnsPlayerNotFound()
        {
            var tournamentId = _factory.CreateTournament();


            var postResponse = await _client.PostAsJsonAsync(
                $"/api/tournaments/{tournamentId}/registrations", 99999);


            Assert.Equal(HttpStatusCode.NotFound, postResponse.StatusCode);


            var getResponse = await _client.GetAsync($"/api/tournaments/{tournamentId}/players");
            var players = await getResponse.Content.ReadFromJsonAsync<List<Player>>();


            Assert.Empty(players!);
        }

        [Fact]
        public async Task RegisterPlayer_SamePlayersRegisteredTwice_ReturnsConflict()
        {
            var newPlayer = new Player
            {
                FirstName = "Ronnie",
                LastName = "O'Sullivan",
                Email = "ronnie@test.se"
            };

            var createPlayerResponse = await _client.PostAsJsonAsync("/api/players", newPlayer);
            var createdPlayer = await createPlayerResponse.Content.ReadFromJsonAsync<Player>();

            var tournamentId = _factory.CreateTournament();

            // First registering - Success
            await _client.PostAsJsonAsync(
                $"/api/tournaments/{tournamentId}/registrations", createdPlayer!.Id);

            // Second registering - AlreadyRegistered
            var secondResponse = await _client.PostAsJsonAsync(
                $"/api/tournaments/{tournamentId}/registrations", createdPlayer!.Id);

            Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);

            var getResponse = await _client.GetAsync($"/api/tournaments/{tournamentId}/players");
            var players = await getResponse.Content.ReadFromJsonAsync<List<Player>>();

            // Only one player should be registered
            Assert.Single(players!);
        }

        [Fact]
        public async Task RegisterPlayer_TournamentAlreadyFull_ReturnsConflict()
        {
            var tournamentId = _factory.CreateTournament();

            for (int i = 0; i < 16; i++)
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

            var extraPlayer = new Player
            {
                FirstName = $"Extra",
                LastName = "Test",
                Email = $"extra@test.se"
            };

            var extraCreatePlayerResponse = await _client.PostAsJsonAsync("/api/players", extraPlayer);
            var extraCreatedPlayer = await extraCreatePlayerResponse.Content.ReadFromJsonAsync<Player>();


            var postResponse = await _client.PostAsJsonAsync(
                $"/api/tournaments/{tournamentId}/registrations", extraCreatedPlayer!.Id);


            Assert.Equal(HttpStatusCode.Conflict, postResponse.StatusCode);

            var getResponse = await _client.GetAsync($"/api/tournaments/{tournamentId}/players");
            var players = await getResponse.Content.ReadFromJsonAsync<List<Player>>();

            Assert.Equal(16, players!.Count);
        }

        [Fact]
        public async Task RegisterPlayer_WithNotificationServiceInChain_ReturnsOk()
        {
            var newPlayer = new Player
            {
                FirstName = "John",
                LastName = "Higgins",
                Email = "john@example.com"
            };

            var createPlayerResponse = await _client.PostAsJsonAsync("/api/players", newPlayer);
            var createdPlayer = await createPlayerResponse.Content.ReadFromJsonAsync<Player>();

            _factory.TestNotificationService.SentPlayers.Clear();


            var tournamentId = _factory.CreateTournament();


            var postResponse = await _client.PostAsJsonAsync(
                $"/api/tournaments/{tournamentId}/registrations", createdPlayer!.Id);

            Assert.Equal(HttpStatusCode.OK, postResponse.StatusCode);
            Assert.Single(_factory.TestNotificationService.SentPlayers);
            Assert.Contains(_factory.TestNotificationService.SentPlayers, p => p.Id == createdPlayer.Id);
        }
    }
}
