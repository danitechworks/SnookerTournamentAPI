using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;

namespace SnookerTournamentAPI.Services
{
    public class TournamentService : ITournamentService
    {
        private readonly ITournamentRepository _tournamentRepository;
        private readonly IPlayerRepository _playerRepository;
        private readonly INotificationService _notificationService;

        public TournamentService(ITournamentRepository tournamentRepository,
        IPlayerRepository playerRepository, INotificationService notificationService)
        {
            _tournamentRepository = tournamentRepository;
            _playerRepository = playerRepository;
            _notificationService = notificationService;
        }

        public async Task<List<Tournament>> GetAllAsync()
        {
            return await _tournamentRepository.GetAllAsync();
        }

        public async Task<Tournament?> GetByIdAsync(int id)
        {
            return await _tournamentRepository.GetByIdAsync(id);
        }

        public async Task<RegistrationResult> RegisterPlayerAsync(
            int tournamentId, int playerId)
        {
            var tournament =
                await _tournamentRepository.GetByIdAsync(tournamentId);

            if (tournament is null)
                return RegistrationResult.TournamentNotFound;

            var player =
                await _playerRepository.GetByIdAsync(playerId);

            if (player is null)
                return RegistrationResult.PlayerNotFound;

            // TODO KRAV-04: Förhindra dubbelanmälan.
            if (await _tournamentRepository.IsPlayerRegisteredAsync(tournamentId, playerId))
            {
                return RegistrationResult.AlreadyRegistered;
            }

            // TODO KRAV-05:
            var registrationCount = await _tournamentRepository.GetRegistrationCountAsync(tournamentId);
            var maxPlayers = 16;
            if (registrationCount >= maxPlayers)
            {
                return RegistrationResult.TournamentFull;
            }

            var registration = new TournamentRegistration
            {
                TournamentId = tournamentId,
                PlayerId = playerId
            };

            await _tournamentRepository.AddRegistrationAsync(registration);

            // KRAV VG-01 add notification logic here
            // _notificationService.SendRegistrationConfirmationAsync(player);

            return RegistrationResult.Success;
        }

        public async Task<List<Player>> GetPlayersAsync(int tournamentId)
        {
            // TODO KRAV-06: GetPlayersAsync throws KeyNotFoundException when tournamentId does not exist. 
            var tournament = await _tournamentRepository.GetByIdAsync(tournamentId);

            if (tournament is null)
            {
                throw new KeyNotFoundException("Tournament not found");
            }

            return await _tournamentRepository.GetPlayersAsync(tournamentId);
        }

        public async Task<List<Match>> DrawMatchesAsync(int tournamentId)
        {
            var players = await _tournamentRepository
                .GetPlayersAsync(tournamentId);

            // Skapa lottningen
            // Vad händer om någon försöker lotta sju spelare?
            var matches = CreateDraw(tournamentId, players);

            await _tournamentRepository.AddMatchesAsync(matches);

            return matches;           
        }

        private List<Match> CreateDraw(int tournamentId, List<Player> players)
        {
            // TODO KRAV-07:
            // Hantera även försök till otillåten lottning.
            // Kontrollera minst 8 deltagare och jämnt antal.
            var playerCount = players.Count;

            if (playerCount < 8 || playerCount % 2 != 0)
            {
                throw new InvalidOperationException("Not enough players or odd number of players for draw.");
            }

            // Slumpa och para ihop spelarna.// Varje spelare får förekomma en gång.
            var random = new Random();
            var matches = new List<Match>();
            var shuffledPlayers = players.OrderBy(p => random.Next()).ToList();

            for (int i = 0; i < shuffledPlayers.Count; i += 2)
            {
                var match = new Match
                {
                    TournamentId = tournamentId,
                    Player1Id = shuffledPlayers[i].Id,
                    Player2Id = shuffledPlayers[i + 1].Id
                };
                matches.Add(match);
            }

            return matches;
        }
    }
}
