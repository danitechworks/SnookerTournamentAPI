using Moq;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;
using SnookerTournamentAPI.Exceptions;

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

            // Act & Assert
            await Assert.ThrowsAsync<DuplicateEmailException>(() => playerService.CreateAsync(player));
        }
    }
}
