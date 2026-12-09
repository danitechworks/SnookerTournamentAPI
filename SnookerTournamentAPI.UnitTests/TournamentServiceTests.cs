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
                playerRepositoryMock.Object,
                new Mock<INotificationService>().Object);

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
                playerRepositoryMock.Object,
                new Mock<INotificationService>().Object);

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
                playerRepositoryMock.Object,
                new Mock<INotificationService>().Object);

            // Act
            var result = await tournamentService.RegisterPlayerAsync(tournamentId, playerId);

            // Assert
            Assert.Equal(RegistrationResult.TournamentNotFound, result);
        }

        //| UT-012 | KRAV-04 | A registered player can register for a tournament only once | TournamentService.RegisterPlayerAsync returns RegistrationResult.AlreadyRegistered |
        [Fact]
        public async Task RegisterPlayerAsync_ShouldReturnAlreadyRegistered_WhenPlayerIsAlreadyRegisteredForTournament()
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
            // Simulate that the player is already registered for the tournament
            tournamentRepositoryMock
                .Setup(repo => repo.IsPlayerRegisteredAsync(tournamentId, playerId))
                .ReturnsAsync(true);
            var tournamentService = new TournamentService(
                tournamentRepositoryMock.Object,
                playerRepositoryMock.Object,
                new Mock<INotificationService>().Object);

            // Act
            var result = await tournamentService.RegisterPlayerAsync(tournamentId, playerId);

            // Assert
            Assert.Equal(RegistrationResult.AlreadyRegistered, result);
        }

        //| UT-013 and UT-014 | KRAV-05 | A tournament with 16 players cannot be registered for when a 17th player tries to register, allows registration when 15 players are registered | TournamentService.RegisterPlayerAsync returns RegistrationResult.TournamentFull (16 players) or RegistrationResult.Success (15 players) |
        [Theory]
        [InlineData(16, RegistrationResult.TournamentFull)] // UT-013
        [InlineData(15, RegistrationResult.Success)]        // UT-014
        public async Task RegisterPlayerAsync_ShouldRespectTournamentCapacity(int registrationCount, RegistrationResult expectedResult)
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
            // Simulate that the tournament is full
            tournamentRepositoryMock
                .Setup(repo => repo.GetRegistrationCountAsync(tournamentId))
                .ReturnsAsync(registrationCount);
            var tournamentService = new TournamentService(
                tournamentRepositoryMock.Object,
                playerRepositoryMock.Object,
                new Mock<INotificationService>().Object);

            // Act
            var result = await tournamentService.RegisterPlayerAsync(tournamentId, playerId);

            // Assert
            Assert.Equal(expectedResult, result);
        }

        // | UT-015 | KRAV-06 | Retrieve all players from an existing tournament | TournamentService.GetPlayersAsync returns a list of all tournament players |
        [Fact]
        public async Task GetPlayersAsync_ShouldReturnAllPlayers_WhenTournamentExists()
        {
            // Arrange
            var tournamentId = 1;

            var tournamentRepositoryMock = new Mock<ITournamentRepository>();

            tournamentRepositoryMock
                .Setup(repo => repo.GetByIdAsync(tournamentId))
                .ReturnsAsync(new Tournament { Id = tournamentId });
            tournamentRepositoryMock    
                .Setup(repo => repo.GetPlayersAsync(tournamentId))
                .ReturnsAsync(new List<Player> { new Player { Id = 1 }, new Player { Id = 2 } });

            var tournamentService = new TournamentService(
                tournamentRepositoryMock.Object,
                new Mock<IPlayerRepository>().Object,
                new Mock<INotificationService>().Object);

            // Act
            var result = await tournamentService.GetPlayersAsync(tournamentId);

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Contains(result, player => player.Id == 1);
            Assert.Contains(result, player => player.Id == 2);
        }

        // | UT-016 | KRAV-06 | Retrieve all players from a nonexistent tournament | TournamentService.GetPlayersAsync throws KeyNotFoundException |
        [Fact]
        public async Task GetPlayersAsync_ShouldThrowKeyNotFoundException_WhenTournamentDoesNotExist()
        {
            // Arrange
            var tournamentId = 1;

            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            tournamentRepositoryMock
                .Setup(repo => repo.GetByIdAsync(tournamentId))
                .ReturnsAsync((Tournament?)null);

            var tournamentService = new TournamentService(
                tournamentRepositoryMock.Object,
                new Mock<IPlayerRepository>().Object,
                new Mock<INotificationService>().Object);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => tournamentService.GetPlayersAsync(tournamentId));

        }

        // | UT-017 and UT-018 | KRAV-07 | Draw with 8 registered players | TournamentService.DrawMatchesAsync returns 4 matches and a draw with 8 players returns 4 matches |
        [Theory]
        [InlineData(8, 4)] // UT-017
        [InlineData(16, 8)] // UT-018
        public async Task DrawMatchesAsync_ShouldReturnExpectedNumberOfMatches_WhenTournamentHasSpecifiedNumberOfPlayers(int playerCount, int expectedMatchCount)
        {
            // Arrange
            var tournamentId = 1;

            var players = Enumerable.Range(1, playerCount)
                .Select(id => new Player { Id = id })
                .ToList();

            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            tournamentRepositoryMock
                .Setup(repo => repo.GetPlayersAsync(tournamentId))
                .ReturnsAsync(players);

            var tournamentService = new TournamentService(
                tournamentRepositoryMock.Object,
                new Mock<IPlayerRepository>().Object,
                new Mock<INotificationService>().Object);

            // Act
            var result = await tournamentService.DrawMatchesAsync(tournamentId);

            // Assert
            Assert.Equal(expectedMatchCount, result.Count);
        }

        // | UT-019–UT-021 | KRAV-07 | A draw requires at least 8 players and an even count. Reject 6 (too few), 7 (too few and odd), and 9 (odd). | TournamentService.DrawMatchesAsync throws InvalidOperationException |
        [Theory]
        [InlineData(6)]
        [InlineData(7)]
        [InlineData(9)]
        public async Task DrawMatchesAsync_ShouldThrowInvalidOperationException_WhenTournamentHasInvalidPlayerCount(int playerCount)
        {
            // Arrange
            var tournamentId = 1;

            var players = Enumerable.Range(1, playerCount)
                .Select(id => new Player { Id = id })
                .ToList();

            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            tournamentRepositoryMock
                .Setup(repo => repo.GetPlayersAsync(tournamentId))
                .ReturnsAsync(players);

            var tournamentService = new TournamentService(
                tournamentRepositoryMock.Object,
                new Mock<IPlayerRepository>().Object,
                new Mock<INotificationService>().Object);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => tournamentService.DrawMatchesAsync(tournamentId));
        }

        // | UT-022 | KRAV-07 | Each player appears in draw| Every registered player appears exactly once across all matches |
        [Fact]
        public async Task DrawMatchesAsync_ShouldIncludeAllPlayersExactlyOnce_WhenTournamentHasValidPlayerCount()
        {
            // Arrange
            var tournamentId = 1;
            var playerCount = 8;
            var players = Enumerable.Range(1, playerCount)
                .Select(id => new Player { Id = id })
                .ToList();

            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            tournamentRepositoryMock
                .Setup(repo => repo.GetPlayersAsync(tournamentId))
                .ReturnsAsync(players);

            var tournamentService = new TournamentService(
                tournamentRepositoryMock.Object,
                new Mock<IPlayerRepository>().Object,
                new Mock<INotificationService>().Object);

            // Act
            var matches = await tournamentService.DrawMatchesAsync(tournamentId);

            // Assert
            var allPlayerIdsInMatches = matches
                .SelectMany(m => new[] { m.Player1Id, m.Player2Id })
                .ToList();

            foreach (var player in players)
            {
                Assert.Equal(1, allPlayerIdsInMatches.Count(id => id == player.Id));
            }

            Assert.Equal(players.Count, allPlayerIdsInMatches.Count);
        }

        // | UT-023 | KRAV-VG01 | Confirmation is sent when a player registers for a tournament | INotificationService.SendRegistrationConfirmationAsync is called exactly once with the registered player |

        [Fact]
        public async Task RegisterPlayerAsync_ShouldSendConfirmation_WhenPlayerRegistersForTournament()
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

            var notificationServiceMock = new Mock<INotificationService>();

            var tournamentService = new TournamentService(
                tournamentRepositoryMock.Object,
                playerRepositoryMock.Object,
                notificationServiceMock.Object);

            // Act
            var result = await tournamentService.RegisterPlayerAsync(tournamentId, playerId);

            // Assert
            Assert.Equal(RegistrationResult.Success, result);
            notificationServiceMock.Verify(
                service => service.SendRegistrationConfirmationAsync(It.Is<Player>(p => p.Id == playerId)),
                Times.Once);
        }

        // | UT-024 | KRAV-VG01 | Confirmation is not sent when a player is already registered for the same tournament | INotificationService.SendRegistrationConfirmationAsync is never called |
        [Fact]
        public async Task RegisterPlayerAsync_ShouldNotSendConfirmation_WhenPlayerIsAlreadyRegisteredForTournament()
        {
            // Arrange
            var tournamentId = 1;
            var playerId = 42;

            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            tournamentRepositoryMock
                .Setup(repo => repo.GetByIdAsync(tournamentId))
                .ReturnsAsync(new Tournament { Id = tournamentId });

            tournamentRepositoryMock
                .Setup(repo => repo.IsPlayerRegisteredAsync(tournamentId, playerId))
                .ReturnsAsync(true);

            var playerRepositoryMock = new Mock<IPlayerRepository>();
            playerRepositoryMock
                .Setup(repo => repo.GetByIdAsync(playerId))
                .ReturnsAsync(new Player { Id = playerId });

            var notificationServiceMock = new Mock<INotificationService>();

            var tournamentService = new TournamentService(
                tournamentRepositoryMock.Object,
                playerRepositoryMock.Object,
                notificationServiceMock.Object);

            // Act
            var result = await tournamentService.RegisterPlayerAsync(tournamentId, playerId);

            // Assert
            Assert.Equal(RegistrationResult.AlreadyRegistered, result);
            notificationServiceMock.Verify(
                service => service.SendRegistrationConfirmationAsync(It.IsAny<Player>()),
                Times.Never());
        }

        // | UT-025 | KRAV-VG01 | Confirmation is not sent when a player attempts to register for a tournament with 16 registered players | INotificationService.SendRegistrationConfirmationAsync is never called |
        [Fact]  
        public async Task RegisterPlayerAsync_ShouldNotSendConfirmation_WhenTournamentIsFull()
        {
            // Arrange
            var tournamentId = 1;
            var playerId = 42;

            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            tournamentRepositoryMock
                .Setup(repo => repo.GetByIdAsync(tournamentId))
                .ReturnsAsync(new Tournament { Id = tournamentId });
            tournamentRepositoryMock
                .Setup(repo => repo.GetRegistrationCountAsync(tournamentId))
                .ReturnsAsync(16);

            var playerRepositoryMock = new Mock<IPlayerRepository>();
            playerRepositoryMock
                .Setup(repo => repo.GetByIdAsync(playerId))
                .ReturnsAsync(new Player { Id = playerId });

            var notificationServiceMock = new Mock<INotificationService>();

            var tournamentService = new TournamentService(
                tournamentRepositoryMock.Object,
                playerRepositoryMock.Object,
                notificationServiceMock.Object);

            // Act
            var result = await tournamentService.RegisterPlayerAsync(tournamentId, playerId);

            // Assert
            Assert.Equal(RegistrationResult.TournamentFull, result);
            notificationServiceMock.Verify(
                service => service.SendRegistrationConfirmationAsync(It.IsAny<Player>()),
                Times.Never());
        }
    }
}
