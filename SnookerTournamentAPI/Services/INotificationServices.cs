using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Services;

namespace SnookerTournamentAPI.Services;

public interface INotificationService
{
    Task SendRegistrationConfirmationAsync(Player player);
}
