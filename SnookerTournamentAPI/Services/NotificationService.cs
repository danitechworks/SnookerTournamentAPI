using Microsoft.Extensions.Logging;
using SnookerTournamentAPI.Models;

namespace SnookerTournamentAPI.Services;

public class NotificationService : INotificationService
{
    // logger is injected via dependency injection and is used to log information about the registration confirmation process.
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(ILogger<NotificationService> logger)
    {
        _logger = logger;
    }

    public Task SendRegistrationConfirmationAsync(Player player)
    {
        _logger.LogInformation(
            "Tournament registration confirmed for player {PlayerId}.",
            player.Id);

        return Task.CompletedTask;
    }
}
