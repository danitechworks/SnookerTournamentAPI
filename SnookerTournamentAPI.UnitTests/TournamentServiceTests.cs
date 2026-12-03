using Moq;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;

namespace SnookerTournamentAPI.UnitTests
{
    public class TournamentServiceTests
    {
        // | UT-009 | KRAV-03 | Registered player can register for a tournament | 
        [Fact]
        public async Task RegisterPlayerAsync_ShouldReturnSuccess_WhenRegisteredPlayerRegistersForATournament()
        {
            // Arrange
            var tournamentId = 1;
            var playerId = 42;

            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            tournamentRepositoryMock
                .Setup(repo => repo.GetByIdAsync(tournamentId))
                .ReturnsAsync(new Tournament { Id = tournamentId });

            var playerRepositoryMock = new Mock<IPlayerRepository>();
            playerRepositoryMock
                .Setup(repo => repo.GetByIdAsync(playerId))
                .ReturnsAsync(new Player { Id = playerId });

            var tournamentService = new TournamentService(
                tournamentRepositoryMock.Object,
                playerRepositoryMock.Object);

            // Act
            var result = await tournamentService.RegisterPlayerAsync(tournamentId, playerId);

            // Assert
            Assert.Equal(RegistrationResult.Success, result);
        }

        // | UT-010 | KRAV-03 | 
        [Fact]
        public async Task RegisterPlayerAsync_ShouldReturnPlayerNotFound_WhenUnRegisteredPlayerTriesToRegisterForATournament()
        {
            // Arrange
            var tournamentId = 1;
            var playerId = 42;

            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            tournamentRepositoryMock
                .Setup(repo => repo.GetByIdAsync(tournamentId))
                .ReturnsAsync(new Tournament { Id = tournamentId });

            var playerRepositoryMock = new Mock<IPlayerRepository>();
            playerRepositoryMock
                .Setup(repo => repo.GetByIdAsync(playerId))
                .ReturnsAsync((Player?)null);

            var tournamentService = new TournamentService(
                tournamentRepositoryMock.Object,
                playerRepositoryMock.Object);

            // Act
            var result = await tournamentService.RegisterPlayerAsync(tournamentId, playerId);

            // Assert
            Assert.Equal(RegistrationResult.PlayerNotFound, result);
        }


        // UT-011 | KRAV-03
        [Fact]
        public async Task RegisterPlayerAsync_ShouldReturnTournamentNotFound_WhenTournamentDoesNotExist()
        {
            // Arrange
            var tournamentId = 1;
            var playerId = 42;

            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            tournamentRepositoryMock
                .Setup(repo => repo.GetByIdAsync(tournamentId))
                .ReturnsAsync((Tournament?)null);

            var playerRepositoryMock = new Mock<IPlayerRepository>();
            playerRepositoryMock
                .Setup(repo => repo.GetByIdAsync(playerId))
                .ReturnsAsync((Player?)null);

            var tournamentService = new TournamentService(
                tournamentRepositoryMock.Object,
                playerRepositoryMock.Object);

            // Act
            var result = await tournamentService.RegisterPlayerAsync(tournamentId, playerId);

            // Assert
            Assert.Equal(RegistrationResult.TournamentNotFound, result);
        }

        // UT-011 | KRAV-04
    }
}
