using Microsoft.Win32;
using Moq;
using SnookerTournamentAPI.Exceptions;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;
using System.Numerics;

namespace SnookerTournamentAPI.UnitTests
{
    public class PlayerServiceTests
    {

        // | UT-001 | KRAV-01 | Register a new player with an unregistered email | PlayerService.CreateAsync returns a new player object |
        [Fact]
        public async Task CreateAsync_ShouldReturnNewPlayerObject_WhenEmailIsNotRegistered()
        {
            // Arrange     
            var player = new Player
            {
                Id = 1,
                FirstName = "Test",
                LastName = "Player",
                Email = "test@example.com"
            };

            var playerMockRepository = new Mock<IPlayerRepository>();
            playerMockRepository
                .Setup(repo => repo.AddAsync(player))
                .Returns(Task.CompletedTask);

            var playerService = new PlayerService(
                playerMockRepository.Object);

            // Act
            var result = await playerService.CreateAsync(player);

            // Assert
            Assert.NotNull(result);
        }

        // | UT-002 | KRAV-01 | Register a player with existing email | PlayerService.CreateAsync throws DuplicateEmailException |
        [Fact]
        public async Task CreateAsync_ShouldThrowDuplicateEmailException_WhenEmailIsAlreadyRegistered()
        {
            // Arrange
            var player = new Player
            {
                FirstName = "Test",
                LastName = "Player1",
                Email = "testduplicateEmail@example.com"
            };

            var playerMockRepository = new Mock<IPlayerRepository>();
            playerMockRepository
                .Setup(repo => repo.EmailExistsAsync(player.Email))
                .ReturnsAsync(true);

            var playerService = new PlayerService(
                playerMockRepository.Object);

            // Act & Assert
            await Assert.ThrowsAsync<DuplicateEmailException>(() => playerService.CreateAsync(player));
        }

        //| UT-003, UT-004, UT-005 | KRAV-01 | Register a player without first name, last name or email | PlayerService.CreateAsync throws ArgumentException |

        [Theory]
        [InlineData(null, "Player", "test@example.com")]
        [InlineData("Test", null, "test@example.com")]
        [InlineData("Test", "Player", null)]
        public async Task CreateAsync_ShouldThrowArgumentException_WhenRequiredFieldsAreMissing(string firstName, string lastName, string email)
        {
            // Arrange
            var player = new Player
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email
            };

            var playerMockRepository = new Mock<IPlayerRepository>();
            playerMockRepository
                .Setup(repo => repo.AddAsync(player))
                .Returns(Task.CompletedTask);

            var playerService = new PlayerService(
                playerMockRepository.Object);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => playerService.CreateAsync(player));
        }

        // | UT-006 | KRAV-02 | Retrieve all players | PlayerService.GetAllAsync returns a list of all players |
        [Fact]
        public async Task GetAllAsync_ShouldReturnAllPlayers_WhenRetrievingAllPlayers()
        {
            // Arrange
            var player1 = new Player
            {
                Id = 1,
                FirstName = "Test",
                LastName = "Player1",
                Email = "test1@example.com"
            };

            var player2 = new Player
            {
                Id = 2,
                FirstName = "Test",
                LastName = "Player2",
                Email = "test2@example.com"
            };

            var playerMockRepository = new Mock<IPlayerRepository>();
            playerMockRepository
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(new List<Player> { player1, player2 });

            var playerService = new PlayerService(
                playerMockRepository.Object);

            // Act
            var result = await playerService.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Contains(result, player => player.Id == player1.Id);
            Assert.Contains(result, player => player.Id == player2.Id);
        }

        // | UT-007 | KRAV-02 | Retrieve a player by ID | PlayerService.GetByIdAsync returns the correct player object |
        [Fact]
        public async Task GetByIdAsync_ShouldReturnCorrectPlayer_WhenRetrievedById()
        {
            // Arrange
            var id = 10;
            var player = new Player
            {
                Id = id,
                FirstName = "Test",
                LastName = "Player",
                Email = "test@example.com"
            };

            var playerMockRepository = new Mock<IPlayerRepository>();
            playerMockRepository
                .Setup(repo => repo.GetByIdAsync(id))
                .ReturnsAsync(player);

            var playerService = new PlayerService(
                playerMockRepository.Object);

            // Act
            var result = await playerService.GetByIdAsync(id);

            // Assert
            Assert.Same(player, result);
        }

        // | UT-008 | KRAV-02 | Retrieve a player by nonexistent ID | PlayerService.GetByIdAsync returns null |
        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenPlayerIdDoesNotExist()
        {
            // Arrange
            var id = 10;
            var playerMockRepository = new Mock<IPlayerRepository>();
            playerMockRepository
                .Setup(repo => repo.GetByIdAsync(id))
                .ReturnsAsync((Player?)null);

            var playerService = new PlayerService(
                playerMockRepository.Object);

            // Act
            var result = await playerService.GetByIdAsync(id);

            // Assert
            Assert.Null(result);
        }
    }
}
