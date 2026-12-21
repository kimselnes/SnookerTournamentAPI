using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Services;

namespace SnookerTournamentAPI.IntegrationTests
{
    public class TestNotificationService : INotificationService
    {
        public List<Player> SentPlayers { get; set; } = new();
        public Task SendRegistrationConfirmationAsync(Player player)
        {
            SentPlayers.Add(player);
            return Task.CompletedTask;
        }
    }
}
