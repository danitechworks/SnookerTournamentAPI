using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SnookerTournamentAPI.Data;
using SnookerTournamentAPI.Services;

namespace SnookerTournamentAPI.IntegrationTests
{
    public class TestWebApplicationFactory : WebApplicationFactory<Program>
    {
        private readonly SqliteConnection _connection = new("Data Source=:memory:");
        public RecordingNotificationService Notifier { get; } = new();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            builder.ConfigureServices(services =>
            {
                services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
                services.RemoveAll<ApplicationDbContext>();

                _connection.Open();

                services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseSqlite(_connection));

                // Replace the INotificationService with the RecordingNotificationService for testing
                services.RemoveAll<INotificationService>();
                services.AddSingleton<INotificationService>(Notifier);
            });
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (disposing)
            {
                _connection.Dispose();
            }
        }

        public async Task ResetDatabaseAsync()
        {
            using var scope = Services.CreateScope();
            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            await context.Database.EnsureCreatedAsync();

            await context.Matches.ExecuteDeleteAsync();
            await context.TournamentRegistrations.ExecuteDeleteAsync();
            await context.Tournaments.ExecuteDeleteAsync();
            await context.Players.ExecuteDeleteAsync();
        }
    }
}
