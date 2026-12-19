using SnookerTournamentAPI.Models;
using System.Net;
using System.Net.Http.Json;

namespace SnookerTournamentAPI.IntegrationTests.Controllers
{
    public class PlayersApiTests : IClassFixture<TestWebApplicationFactory>
    {
        private readonly TestWebApplicationFactory _factory;
        private readonly HttpClient _client;

        public PlayersApiTests(TestWebApplicationFactory factory)
        {
            _factory = factory;
            _factory.ResetDatabase();
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetPlayers_EmptyDatabase_ReturnsOk()
        {
            var response = await _client.GetAsync("/api/players");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task CreatePlayer_ValidPlayer_ReturnsCreatedPlayerWhichPersisted()
        {
            var newPlayer = new Player
            {
                FirstName = "Ronnie",
                LastName = "O'Sullivan",
                Email = "ronnie@test.se"
            };


            var postResponse = await _client.PostAsJsonAsync("/api/players", newPlayer);

            Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);


            var createdPlayer = await postResponse.Content.ReadFromJsonAsync<Player>();

            Assert.NotNull(createdPlayer);
            Assert.True(createdPlayer!.Id > 0);
            Assert.Equal("ronnie@test.se", createdPlayer.Email);


            var getByIdResponse = await _client.GetAsync($"/api/players/{createdPlayer.Id}");
            var fetched = await getByIdResponse.Content.ReadFromJsonAsync<Player>();

            Assert.Equal(HttpStatusCode.OK, getByIdResponse.StatusCode);
            Assert.Equal(createdPlayer.Id, fetched!.Id);            
        }

        [Fact]
        public async Task GetPlayerById_UnknownId_ReturnsNotFound()
        {
            var response = await _client.GetAsync("api/players/9999");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GetPlayers_AfterCreatingPlayer_ReturnsTheCreatedPlayer()
        {
            var newPlayer = new Player
            {
                FirstName = "Judd",
                LastName = "Trump",
                Email = "judd@test.se"
            };
            await _client.PostAsJsonAsync("/api/players", newPlayer);

            var getResponse = await _client.GetAsync("/api/players");
            var players = await getResponse.Content.ReadFromJsonAsync<List<Player>>();

            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
            Assert.NotNull(players);
            Assert.Contains(players!, p => p.Email == "judd@test.se");
        }

    }
}