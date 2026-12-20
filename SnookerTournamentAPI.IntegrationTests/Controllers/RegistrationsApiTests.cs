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
    }
}
