using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Services;

namespace SnookerTournamentAPI.IntegrationTests;

public class RecordingNotificationService : INotificationService
{
    public List<int> ConfirmedPlayerIds { get; } = new();

    public Task SendRegistrationConfirmationAsync(Player player)
    {
        ConfirmedPlayerIds.Add(player.Id);
        return Task.CompletedTask;
    }
}
