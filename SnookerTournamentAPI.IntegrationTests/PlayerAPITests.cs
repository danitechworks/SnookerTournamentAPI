using System.Net;
using System.Net.Http.Json;
using SnookerTournamentAPI.Models;

namespace SnookerTournamentAPI.IntegrationTests
{
    public class PlayerAPITests : IClassFixture<TestWebApplicationFactory>
    {
        private readonly TestWebApplicationFactory _factory;

        public PlayerAPITests(TestWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task GetPlayers_ShouldReturnEmptyList_WhenDatabaseIsEmpty()
        {
            // Arrange
            await _factory.ResetDatabaseAsync();
            var client = _factory.CreateClient();

            // Act
            var response = await client.GetAsync("/api/players");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var players = await response.Content.ReadFromJsonAsync<List<Player>>();
            Assert.NotNull(players);
            Assert.Empty(players);
        }
    }
}
