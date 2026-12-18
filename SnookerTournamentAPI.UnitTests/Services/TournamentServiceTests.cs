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


        [Fact]
        public async Task RegisterPlayerAsync_IfPlayerAlreadyRegistered_ReturnAlreadyRegistered()
        {
            var tournamentId = 1;
            _mockTournamentRepository
                .Setup(r => r.GetByIdAsync(tournamentId))
                .ReturnsAsync(new Tournament { Id = tournamentId });

            var playerId = 1;
            _mockPlayerRepository
                .Setup(r => r.GetByIdAsync(playerId))
                .ReturnsAsync(new Player { Id = playerId });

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
            _mockTournamentRepository
                .Setup(r => r.GetByIdAsync(tournamentId))
                .ReturnsAsync(new Tournament { Id = tournamentId });

            var playerId = 1;
            _mockPlayerRepository
                .Setup(r => r.GetByIdAsync(playerId))
                .ReturnsAsync(new Player { Id = playerId });

            _mockTournamentRepository
                .Setup(r => r.IsPlayerRegisteredAsync(tournamentId, playerId))
                .ReturnsAsync(false);


            var result = await _sut.RegisterPlayerAsync(tournamentId, playerId);


            Assert.Equal(RegistrationResult.Success, result);
            _mockTournamentRepository.Verify(r => r
                .AddRegistrationAsync(It.IsAny<TournamentRegistration>()), Times.Once);
        }



        // RegistrationResult.TournamentFull
        // Task<int> GetRegistrationCountAsync(int tournamentId);
        //    Räknar hur många rader(spelare) det finns i TournamentRegistrations baserat på tournamentId.
        [Theory]
        [InlineData(0, RegistrationResult.Success)]
        [InlineData(15, RegistrationResult.Success)]
        [InlineData(16, RegistrationResult.TournamentFull)]
        [InlineData(17, RegistrationResult.TournamentFull)]
        public async Task RegisterPlayerAsync_RegistrationCount_ReturnsExpectedResult(
            int existingRegisteredPlayers, RegistrationResult expected)
        {
            var tournamentId = 1;
            _mockTournamentRepository
                .Setup(r => r.GetByIdAsync(tournamentId))
                .ReturnsAsync(new Tournament { Id = tournamentId });

            var playerId = 1;
            _mockPlayerRepository
                .Setup(r => r.GetByIdAsync(playerId))
                .ReturnsAsync(new Player { Id = playerId });

            _mockTournamentRepository
                .Setup(r => r.IsPlayerRegisteredAsync(tournamentId, playerId))
                .ReturnsAsync(false);

            _mockTournamentRepository
                .Setup(r => r.GetRegistrationCountAsync(tournamentId))
                .ReturnsAsync(existingRegisteredPlayers);


            var result = await _sut.RegisterPlayerAsync(tournamentId, playerId);


            Assert.Equal(expected, result);
        }


        //[Fact]
        //public async Task RegisterPlayerAsync_TournamentMaxPlayers_ReturnsTournamentFull()
        //{
        //    var tournamentId = 1;
        //    _mockTournamentRepository
        //        .Setup(r => r.GetByIdAsync(tournamentId))
        //        .ReturnsAsync(new Tournament { Id = tournamentId });

        //    var playerId = 1;
        //    _mockPlayerRepository
        //        .Setup(r => r.GetByIdAsync(playerId))
        //        .ReturnsAsync(new Player { Id = playerId });

        //    _mockTournamentRepository
        //        .Setup(r => r.IsPlayerRegisteredAsync(tournamentId, playerId))
        //        .ReturnsAsync(false);

        //    _mockTournamentRepository
        //        .Setup(r => r.GetRegistrationCountAsync(tournamentId))
        //        .ReturnsAsync(16);


        //    var result = await _sut.RegisterPlayerAsync(tournamentId, playerId);


        //    Assert.Equal(RegistrationResult.TournamentFull, result);
        //    _mockTournamentRepository.Verify(r => r
        //        .AddRegistrationAsync(It.IsAny<TournamentRegistration>()), Times.Never);
        //}

        //[Fact]
        //public async Task RegisterPlayerAsync_TournamentNotMaxPlayers_ReturnsSuccess()
        //{
        //    var tournamentId = 1;
        //    _mockTournamentRepository
        //        .Setup(r => r.GetByIdAsync(tournamentId))
        //        .ReturnsAsync(new Tournament { Id = tournamentId });

        //    var playerId = 1;
        //    _mockPlayerRepository
        //        .Setup(r => r.GetByIdAsync(playerId))
        //        .ReturnsAsync(new Player { Id = playerId });

        //    _mockTournamentRepository
        //        .Setup(r => r.IsPlayerRegisteredAsync(tournamentId, playerId))
        //        .ReturnsAsync(false);

        //    _mockTournamentRepository
        //        .Setup(r => r.GetRegistrationCountAsync(tournamentId))
        //        .ReturnsAsync(15);


        //    var result = await _sut.RegisterPlayerAsync(tournamentId, playerId);


        //    Assert.Equal(RegistrationResult.Success, result);
        //    _mockTournamentRepository.Verify(r => r
        //        .AddRegistrationAsync(It.IsAny<TournamentRegistration>()), Times.Once);
        //}
    }
}
