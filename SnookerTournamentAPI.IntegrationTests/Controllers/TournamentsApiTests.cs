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
        public async Task GetPlayers_TournamentInsertsPlayers_ReturnsOkAndContainsCorrectPlayers()
        {

        }
    }
}
