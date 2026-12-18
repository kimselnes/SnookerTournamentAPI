using Moq;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;

namespace SnookerTournamentAPI.UnitTests.Services
{
    public class TournamentServiceTests
    {
        private readonly Mock<ITournamentRepository> _mockTournamentRepository;
        private readonly Mock<IPlayerRepository> _mockPlayerRepository;
        private readonly TournamentService _sut;

        public TournamentServiceTests()
        {
            _mockTournamentRepository = new Mock<ITournamentRepository>();
            _mockPlayerRepository = new Mock<IPlayerRepository>();
            _sut = new TournamentService(_mockTournamentRepository.Object, _mockPlayerRepository.Object);
        }



        //        KRAV-04 – Dubbelanmälan
        // Samma spelare får endast vara anmäld en gång till samma turnering.
        // Ett försök att anmäla samma spelare igen ska nekas.
        [Fact]
        public async Task RegisterPlayerAsync_IfPlayerAlreadyRegistered_ReturnAlreadyRegistered()
        {
            var tournamentId = 1;
            var tournament = new Tournament
            {
                Id = tournamentId
            };

            _mockTournamentRepository
                .Setup(r => r.GetByIdAsync(tournamentId))
                .ReturnsAsync(tournament);

            var playerId = 1;
            var player = new Player
            {
                Id = 1
            };

            _mockPlayerRepository
                .Setup(r => r.GetByIdAsync(playerId))
                .ReturnsAsync(player);

            _mockTournamentRepository
                .Setup(r => r.IsPlayerRegisteredAsync(tournamentId, playerId))
                .ReturnsAsync(true);

            var result = await _sut.RegisterPlayerAsync(tournamentId, playerId);

            Assert.Equal(RegistrationResult.AlreadyRegistered, result);
            _mockTournamentRepository.Verify(r => r
                .AddRegistrationAsync(It.IsAny<TournamentRegistration>()), Times.Never);
        }

        [Fact]
        public async Task RegisterPlayerAsync_NewPlayer_ReturnsSuccess()
        {
            var tournamentId = 1;
            var tournament = new Tournament
            {
                Id = tournamentId
            };

            _mockTournamentRepository
                .Setup(r => r.GetByIdAsync(tournamentId))
                .ReturnsAsync(tournament);

            var playerId = 1;
            var player = new Player
            {
                Id = 1
            };

            _mockPlayerRepository
                .Setup(r => r.GetByIdAsync(playerId))
                .ReturnsAsync(player);

            _mockTournamentRepository
                .Setup(r => r.IsPlayerRegisteredAsync(tournamentId, playerId))
                .ReturnsAsync(true);

            var result = await _sut.RegisterPlayerAsync(tournamentId, playerId);

            Assert.Equal(RegistrationResult.AlreadyRegistered, result);
            _mockTournamentRepository.Verify(r => r
                .AddRegistrationAsync(It.IsAny<TournamentRegistration>()), Times.Never);
        }
















        //public async Task<RegistrationResult> RegisterPlayerAsync(int tournamentId, int playerId)

        //    var tournament = await _tournamentRepository.GetByIdAsync(tournamentId);

        //    if (tournament is null) return RegistrationResult.TournamentNotFound;

        //    var player = await _playerRepository.GetByIdAsync(playerId);

        //    if (player is null) return RegistrationResult.PlayerNotFound;
    }
}
