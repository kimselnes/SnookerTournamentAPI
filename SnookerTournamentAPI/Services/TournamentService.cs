using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;

namespace SnookerTournamentAPI.Services
{
    public class TournamentService : ITournamentService
    {
        private readonly ITournamentRepository _tournamentRepository;
        private readonly IPlayerRepository _playerRepository;
        private readonly IDrawGenerator _drawGenerator;
        private readonly INotificationService _notificationService;

        public TournamentService(
            ITournamentRepository tournamentRepository,
            IPlayerRepository playerRepository,
            IDrawGenerator drawGenerator,
            INotificationService notificationService)

        {
            _tournamentRepository = tournamentRepository;
            _playerRepository = playerRepository;
            _drawGenerator = drawGenerator;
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

            // TODO KRAV-04:
            // Förhindra dubbelanmälan.
            if (await _tournamentRepository.IsPlayerRegisteredAsync(tournamentId, playerId))
                return RegistrationResult.AlreadyRegistered;

            // TODO KRAV-05:
            // Maximalt 16 deltagare.
            if (await _tournamentRepository.GetRegistrationCountAsync(tournamentId) >= 16)
                return RegistrationResult.TournamentFull;

            var registration = new TournamentRegistration
            {
                TournamentId = tournamentId,
                PlayerId = playerId
            };

            await _tournamentRepository.AddRegistrationAsync(registration);
            await _notificationService.SendRegistrationConfirmationAsync(player);

            return RegistrationResult.Success;
        }

        public async Task<List<Player>> GetPlayersAsync(int tournamentId)
        {
            return await _tournamentRepository.GetPlayersAsync(tournamentId);
        }

        public async Task<List<Match>> DrawMatchesAsync(int tournamentId)
        {
            var tournament = await _tournamentRepository.GetByIdAsync(tournamentId);
            if (tournament == null)
                throw new KeyNotFoundException($"Turneringen med id {tournamentId} finns inte.");

            var players = await _tournamentRepository
                .GetPlayersAsync(tournamentId);

            // Skapa lottningen
            // Vad händer om någon försöker lotta sju spelare?
            var matches = _drawGenerator.GenerateMatches(tournamentId, players);

            await _tournamentRepository.AddMatchesAsync(matches);

            return matches;
        }

        // TODO KRAV-07:
        // Kontrollera minst 8 deltagare och jämnt antal.
        // Slumpa och para ihop spelarna.
        // Varje spelare får förekomma en gång.
        // Hantera även försök till otillåten lottning.
    }
}
