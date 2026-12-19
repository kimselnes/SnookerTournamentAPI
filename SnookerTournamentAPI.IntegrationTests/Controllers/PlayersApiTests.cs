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

        }

    }
}
