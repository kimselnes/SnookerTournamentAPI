using SnookerTournamentAPI.Models;

namespace SnookerTournamentAPI.Services
{
    public class EmailNotificationService : INotificationService
    {
        public Task SendRegistrationConfirmationAsync(Player player)
        {
            // Placeholder for testing
            return Task.CompletedTask;
        }
    }
}
