using SnookerTournamentAPI.Models;

namespace SnookerTournamentAPI.Services
{
    public interface INotificationService
    {
        Task SendRegistrationConfirmationAsync(Player player);
    }
}
