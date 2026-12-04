using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Win32;
using SnookerTournamentAPI.Models;
using System.Net;
using System.Net.Http.Json;
using System.Numerics;

namespace SnookerTournamentAPI.IntegrationTests
{
    public class PlayerAPITests : IClassFixture<TestWebApplicationFactory>
    {
        private readonly TestWebApplicationFactory _factory;

        public PlayerAPITests(TestWebApplicationFactory factory)
        {
            _factory = factory;
        }

        // | IT-007 | KRAV-01 | Register a new player with a client-supplied ID | POST /api/players returns HTTP 201 Created with a database-generated ID instead of the client - supplied ID. |
        [Fact]
        public async Task CreatePlayer_ShouldReturnDatabaseGeneratedId_WhenClientSuppliesId()
        {
            // Arrange
            await _factory.ResetDatabaseAsync();
            var client = _factory.CreateClient();
            var suppliedId = 999; // Client-supplied ID, which should be ignored by the server    
            var request = new Player
            {
                Id = suppliedId,
                FirstName = "Test",
                LastName = "Player",
                Email = "test@example.com"
            };

            // Act
            var response = await client.PostAsJsonAsync("/api/players", request);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var createdPlayer = await response.Content.ReadFromJsonAsync<Player>();
            Assert.NotNull(createdPlayer);
            Assert.NotEqual(suppliedId, createdPlayer.Id);
        }

        // | IT-001 | KRAV-02 | Retrieve all players when the test database contains no players | GET /api/players returns HTTP 200 OK with an empty JSON array (`[]`). |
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
