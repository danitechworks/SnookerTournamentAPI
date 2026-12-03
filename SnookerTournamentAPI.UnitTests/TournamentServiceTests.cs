using Moq;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;

namespace SnookerTournamentAPI.UnitTests
{
    public class TournamentServiceTests
    {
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
