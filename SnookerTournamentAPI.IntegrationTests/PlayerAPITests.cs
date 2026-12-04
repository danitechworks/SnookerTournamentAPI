using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Win32;
using SnookerTournamentAPI.DTOs;
using SnookerTournamentAPI.Models;
using System.ComponentModel;
using System.Net;
using System.Net.Http.Json;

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

        // | IT-003 | KRAV-01 | Register a new player through the API and retrieve the saved player | POST /api/players returns 201 Created, and GET /api/players/{id} returns 200 OK with the submitted details. |
        [Fact]
        public async Task CreatePlayer_ShouldReturnSavedPlayer_WhenRetrievedById()
        {
            // Arrange
            await _factory.ResetDatabaseAsync();
            var client = _factory.CreateClient();

            var request = new CreatePlayerRequestDTO
            { 
                FirstName = "Test",
                LastName = "Player",
                Email = "test@example.com"
            };

            // Act
            var response = await client.PostAsJsonAsync("/api/players", request);
            var createdPlayer = await response.Content.ReadFromJsonAsync<Player>();

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            Assert.NotNull(createdPlayer);

            var getResponse = await client.GetAsync($"/api/players/{createdPlayer.Id}");
            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

            var retrievedPlayer = await getResponse.Content.ReadFromJsonAsync<Player>();
            Assert.NotNull(retrievedPlayer);
            Assert.Equal(createdPlayer.Id, retrievedPlayer.Id);
            Assert.Equal(request.FirstName, retrievedPlayer.FirstName);
            Assert.Equal(request.LastName, retrievedPlayer.LastName);
            Assert.Equal(request.Email, retrievedPlayer.Email);
        }

        // | IT-008 | KRAV-01 | Attempt to register a new player without a first name, last name, or email (one missing field per request) | POST /api/players returns HTTP 400 Bad Request |
        [Theory]
        [InlineData(null, "Player", "test@example.com")]
        [InlineData("Test", null, "test@example.com")]
        [InlineData("Test", "Player", null)]
        public async Task CreatePlayer_ShouldReturnBadRequest_WhenMissingRequiredField(string firstName, string lastName, string email)
        {
            // Arrange
            await _factory.ResetDatabaseAsync();
            var client = _factory.CreateClient();

            var request = new CreatePlayerRequestDTO
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email
            };

            // Act
            var response = await client.PostAsJsonAsync("/api/players", request);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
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

        // | IT-002 | KRAV-02 | Retrieve a specific player by ID when the test database contains two players | GET / api / players/{id} returns HTTP 200 OK with correct player and ID |
        [Fact]
        public async Task GetPlayerById_ShouldReturnCorrectPlayer_WhenDatabaseContainsTwoPlayers()
        {
            // Arrange
            await _factory.ResetDatabaseAsync();
            var client = _factory.CreateClient();

            var player1 = new CreatePlayerRequestDTO
            {
                FirstName = "Test",
                LastName = "Player1",
                Email = "test1@example.com"
            };

            var player2 = new CreatePlayerRequestDTO
            {
                FirstName = "Test",
                LastName = "Player2",
                Email = "test2@example.com"
            };

            var firstPost = await client.PostAsJsonAsync("/api/players", player1);
            Assert.Equal(HttpStatusCode.Created, firstPost.StatusCode);

            var savedPlayer1 = await firstPost.Content.ReadFromJsonAsync<Player>();

            var secondPost = await client.PostAsJsonAsync("/api/players", player2);
            Assert.Equal(HttpStatusCode.Created, secondPost.StatusCode);

            var savedPlayer2 = await secondPost.Content.ReadFromJsonAsync<Player>();
            Assert.NotNull(savedPlayer2);

            // Act
            var response = await client.GetAsync($"/api/players/{savedPlayer2.Id}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var retrievedPlayer = await response.Content.ReadFromJsonAsync<Player>();
            Assert.NotNull(retrievedPlayer);
            Assert.Equal(savedPlayer2.Id, retrievedPlayer.Id);
            Assert.Equal(savedPlayer2.Email, retrievedPlayer.Email);
            Assert.Equal(savedPlayer2.FirstName, retrievedPlayer.FirstName);
            Assert.Equal(savedPlayer2.LastName, retrievedPlayer.LastName);
        }
    }
}
