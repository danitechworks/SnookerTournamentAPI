using SnookerTournamentAPI.DTOs;
using SnookerTournamentAPI.Models;
using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using SnookerTournamentAPI.Data;

namespace SnookerTournamentAPI.IntegrationTests
{
    public class TournamentAPITests : IClassFixture<TestWebApplicationFactory>
    {
        private readonly TestWebApplicationFactory _factory;
        public TournamentAPITests(TestWebApplicationFactory factory)
        {
            _factory = factory;
        }   
    
        // | IT-004 | KRAV-03, KRAV-06 | Register an existing player for a tournament and retrieve its participants | POST /api/tournaments/{tournamentId/registrations succeeds, and GET /api/tournaments/{tournamentId/ players returns HTTP 200 OK with the registered player in the participant list |
        [Fact]
        public async Task RegisterPlayerForTournament_ShouldReturnRegisteredPlayer_WhenRetrievedByTournamentId()
        {
            // Arrange
            await _factory.ResetDatabaseAsync();
            var client = _factory.CreateClient();
            
            var player = new CreatePlayerRequestDTO
            {
                FirstName = "Test",
                LastName = "Player",
                Email = "test.player@example.com"
            };

            var postPlayer = await client.PostAsJsonAsync("/api/players", player);
            Assert.Equal(HttpStatusCode.Created, postPlayer.StatusCode);

            var savedPlayer = await postPlayer.Content.ReadFromJsonAsync<Player>();
            Assert.NotNull(savedPlayer);

            var tournament = new Tournament
            {
                Name = "Test Tournament",
            };

            using var scope = _factory.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            dbContext.Tournaments.Add(tournament);
            await dbContext.SaveChangesAsync();

            // Act
            var postResponse = await client.PostAsJsonAsync($"/api/tournaments/{tournament.Id}/registrations", savedPlayer.Id);            

            var getResponse = await client.GetAsync($"/api/tournaments/{tournament.Id}/players");

            var registeredPlayers = await getResponse.Content.ReadFromJsonAsync<List<Player>>();

            // Assert
            Assert.Equal(HttpStatusCode.OK, postResponse.StatusCode);
            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

            Assert.NotNull(registeredPlayers);
            Assert.Contains(registeredPlayers, p => p.Id == savedPlayer.Id);

        }

        // | IT-005 | KRAV-03 | Attempt to register a nonexistent player for an existing tournament with no participants | POST /api/tournaments/{tournamentId}/registrations returns HTTP 404 Not Found, and GET /api/tournaments/{tournamentId}/players returns an empty list |

        [Fact]
        public async Task RegisterNonexistentPlayerForTournament_ShouldReturnNotFound_WhenRetrievedByTournamentId()
        {
            // Arrange
            await _factory.ResetDatabaseAsync();
            var client = _factory.CreateClient();
            var playerId = 999;

            var tournament = new Tournament
            {
                Name = "Test Tournament",
            };

            using var scope = _factory.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            dbContext.Tournaments.Add(tournament);
            await dbContext.SaveChangesAsync();

            // Act
            var postResponse = await client.PostAsJsonAsync($"/api/tournaments/{tournament.Id}/registrations", playerId);

            var getResponse = await client.GetAsync($"/api/tournaments/{tournament.Id}/players");
            var registeredPlayers = await getResponse.Content.ReadFromJsonAsync<List<Player>>();

            // Assert
            // non existent player not found 
            Assert.Equal(HttpStatusCode.NotFound, postResponse.StatusCode);


            // tournament has no registered players
            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
            Assert.NotNull(registeredPlayers);
            Assert.Empty(registeredPlayers);
        }

        // | IT-009 | KRAV-06 | Retrieve participants for a nonexistent tournament | GET /api/tournaments/{tournamentId}/players returns HTTP 404 Not Found |
        [Fact]
        public async Task GetPlayersForNonexistentTournament_ShouldReturnNotFound()
        {
            // Arrange
            await _factory.ResetDatabaseAsync();
            var client = _factory.CreateClient();

            // Act
            var getResponse = await client.GetAsync("/api/tournaments/999/players");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        }

        // | IT-010 | KRAV-07 | Attempt a draw with 6, 7, or 9 registered players | POST /api/tournaments/{tournamentId}/draw returns HTTP 400 Bad Request for each invalid participant count |
        [Theory]
        [InlineData(6)]
        [InlineData(7)]
        [InlineData(9)]
        public async Task DrawWithInvalidPlayerCount_ShouldReturnBadRequest(int playerCount)
        {
            // Arrange
            await _factory.ResetDatabaseAsync();
            var client = _factory.CreateClient();

            var tournament = new Tournament
            {
                Name = "Test Tournament",
            };

            using var scope = _factory.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            dbContext.Tournaments.Add(tournament);
            await dbContext.SaveChangesAsync();

            for (int i = 0; i < playerCount; i++)
            {
                var player = new Player
                {
                    FirstName = $"Player{i + 1}",
                    LastName = "Test",
                    Email = $"player{i + 1}@test.com"
                };
                dbContext.Players.Add(player);
                await dbContext.SaveChangesAsync();

                var registration = new TournamentRegistration
                {
                    TournamentId = tournament.Id,
                    PlayerId = player.Id
                };
                
                dbContext.TournamentRegistrations.Add(registration);
            }
            await dbContext.SaveChangesAsync();

            // Act
            var postResponse = await client.PostAsync($"/api/tournaments/{tournament.Id}/draw", null);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, postResponse.StatusCode);
        }

        // | IT-006 | KRAV-VG01 | Successfully register a player through the API with a recording test notifier | POST /api/tournaments/{tournamentId}/registrations returns HTTP 200 OK, and the test notifier records exactly one confirmation for the registered player |
        [Fact]
        public async Task RegisterPlayerAsync_ShouldSendConfirmation_WhenPlayerIsSuccessfullyRegistered()
        {
            // Arrange
            await _factory.ResetDatabaseAsync();
            var client = _factory.CreateClient();

            var tournament = new Tournament
            {
                Name = "Test Tournament",
            };

            using var scope = _factory.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            dbContext.Tournaments.Add(tournament);
            await dbContext.SaveChangesAsync();

            var player = new Player
            {
                FirstName = "Test",
                LastName = "Player",
                Email = "test.player@example.com"
            };
            dbContext.Players.Add(player);
            await dbContext.SaveChangesAsync();

            // Use the recorder registered with the test API and clear any calls from earlier tests.
            var notifier = _factory.Notifier;
            notifier.ConfirmedPlayerIds.Clear();

            // Act
            var postResponse = await client.PostAsJsonAsync(
                $"/api/tournaments/{tournament.Id}/registrations",
                player.Id);

            // Assert
            Assert.Equal(HttpStatusCode.OK, postResponse.StatusCode);
            Assert.Equal(player.Id, Assert.Single(notifier.ConfirmedPlayerIds));
        }
    }
}
