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
        private readonly Mock<IDrawGenerator> _mockDrawGenerator;
        private readonly Mock<INotificationService> _mockNotificationService;
        private readonly TournamentService _sut;

        public TournamentServiceTests()
        {
            _mockTournamentRepository = new Mock<ITournamentRepository>();
            _mockPlayerRepository = new Mock<IPlayerRepository>();
            _mockDrawGenerator = new Mock<IDrawGenerator>();
            _mockNotificationService = new Mock<INotificationService>();

            _sut = new TournamentService(
                _mockTournamentRepository.Object, 
                _mockPlayerRepository.Object, 
                _mockDrawGenerator.Object, 
                _mockNotificationService.Object);
        }


        [Fact]
        public async Task RegisterPlayerAsync_IfPlayerAlreadyRegistered_ReturnsAlreadyRegistered()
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

        [Fact]
        public async Task DrawMatchesAsync_TournamentNotFound_ThrowsKeyNotFoundException()
        {
            _mockTournamentRepository
                .Setup(r => r.GetByIdAsync(999))
                .ReturnsAsync((Tournament?)null);

            await Assert.ThrowsAsync<KeyNotFoundException>(() => _sut.DrawMatchesAsync(999));

            _mockDrawGenerator
                .Verify(s => s.GenerateMatches(It.IsAny<int>(), It.IsAny<List<Player>>()),
                Times.Never);
        }



        [Fact]
        public async Task DrawMatchesAsync_ValidTournament_CallsGeneratorAndSavesMatches()
        {
            var tournamentId = 1;
            _mockTournamentRepository
                .Setup(r => r.GetByIdAsync(tournamentId))
                .ReturnsAsync(new Tournament { Id = tournamentId });

            var players = new List<Player> { new Player { Id = 1 } };
            _mockTournamentRepository
                .Setup(r => r.GetPlayersAsync(tournamentId))
                .ReturnsAsync(players);

            var expected = new List<SnookerTournamentAPI.Models.Match> {
                new() { TournamentId = 1, Player1Id = 1 } };
            _mockDrawGenerator
                .Setup(s => s.GenerateMatches(tournamentId, players))
                .Returns(expected);


            var result = await _sut.DrawMatchesAsync(tournamentId);


            _mockDrawGenerator
                .Verify(s => s.GenerateMatches(tournamentId, players), Times.Once);
            _mockTournamentRepository
                .Verify(s => s.AddMatchesAsync(expected), Times.Once);
            Assert.Equal(expected, result);
        }


        [Fact]
        public async Task RegisterPlayerAsync_TournamentNotFound_ReturnsTournamentNotFound()
        {
            var tournamentId = 999;
            var playerId = 1;

            _mockTournamentRepository
                .Setup(r => r.GetByIdAsync(tournamentId))
                .ReturnsAsync((Tournament?)null);

            var result = await _sut.RegisterPlayerAsync(tournamentId, playerId);

            Assert.Equal(RegistrationResult.TournamentNotFound, result);
            _mockTournamentRepository
                .Verify(r => r.AddRegistrationAsync(It.IsAny<TournamentRegistration>()), Times.Never);
        }

        [Fact]
        public async Task RegisterPlayerAsync_PlayerNotFound_ReturnsPlayerNotFound()
        {
            var tournamentId = 1;
            var playerId = 999;

            _mockTournamentRepository
                .Setup(r => r.GetByIdAsync(tournamentId))
                .ReturnsAsync(new Tournament { Id = tournamentId });

            _mockPlayerRepository
                .Setup(r => r.GetByIdAsync(playerId))
                .ReturnsAsync((Player?)null);

            var result = await _sut.RegisterPlayerAsync(tournamentId, playerId);

            Assert.Equal(RegistrationResult.PlayerNotFound, result);
            _mockTournamentRepository
                .Verify(r => r.AddRegistrationAsync(It.IsAny<TournamentRegistration>()), Times.Never);
        }

        [Fact]
        public async Task RegisterPlayerAsync_SuccessfulRegistration_SendsNotificationOnce()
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


            _mockNotificationService.Verify(s => s.SendRegistrationConfirmationAsync(It.IsAny<Player>()), Times.Once);
            Assert.Equal(RegistrationResult.Success, result);
        }

        [Theory]
        [InlineData(RegistrationResult.TournamentNotFound)]
        [InlineData(RegistrationResult.PlayerNotFound)]
        [InlineData(RegistrationResult.AlreadyRegistered)]
        [InlineData(RegistrationResult.TournamentFull)]
        [InlineData(RegistrationResult.Success)]
        public async Task RegisterPlayerAsync_NotificationSentOnlyOnSuccessfulRegistration(
            RegistrationResult expectedResult)
        {
            var tournamentId = 0;
            var playerId = 0;

            if (expectedResult == RegistrationResult.Success)
            {
                tournamentId = 1;
                _mockTournamentRepository
                    .Setup(r => r.GetByIdAsync(tournamentId))
                    .ReturnsAsync(new Tournament { Id = tournamentId });

                playerId = 1;
                _mockPlayerRepository
                    .Setup(r => r.GetByIdAsync(playerId))
                    .ReturnsAsync(new Player { Id = playerId });

                _mockTournamentRepository
                    .Setup(r => r.IsPlayerRegisteredAsync(tournamentId, playerId))
                    .ReturnsAsync(false);
            }
            else if (expectedResult == RegistrationResult.TournamentNotFound)
            {
                tournamentId = 999;
                _mockTournamentRepository
                .Setup(r => r.GetByIdAsync(tournamentId))
                .ReturnsAsync((Tournament?)null);
            }
            else if (expectedResult == RegistrationResult.PlayerNotFound)
            {
                tournamentId = 1;
                _mockTournamentRepository
                    .Setup(r => r.GetByIdAsync(tournamentId))
                    .ReturnsAsync(new Tournament { Id = tournamentId });

                playerId = 999;
                _mockPlayerRepository
                    .Setup(r => r.GetByIdAsync(playerId))
                    .ReturnsAsync((Player?)null);
            }
            else if (expectedResult == RegistrationResult.AlreadyRegistered)
            {
                tournamentId = 1;
                _mockTournamentRepository
                    .Setup(r => r.GetByIdAsync(tournamentId))
                    .ReturnsAsync(new Tournament { Id = tournamentId });

                playerId = 1;
                _mockPlayerRepository
                    .Setup(r => r.GetByIdAsync(playerId))
                    .ReturnsAsync(new Player { Id = playerId });

                _mockTournamentRepository
                    .Setup(r => r.IsPlayerRegisteredAsync(tournamentId, playerId))
                    .ReturnsAsync(true);
            }
            else if (expectedResult == RegistrationResult.TournamentFull)
            {
                tournamentId = 1;
                _mockTournamentRepository
                    .Setup(r => r.GetByIdAsync(tournamentId))
                    .ReturnsAsync(new Tournament { Id = tournamentId });

                playerId = 1;
                _mockPlayerRepository
                    .Setup(r => r.GetByIdAsync(playerId))
                    .ReturnsAsync(new Player { Id = playerId });

                _mockTournamentRepository
                    .Setup(r => r.IsPlayerRegisteredAsync(tournamentId, playerId))
                    .ReturnsAsync(false);

                _mockTournamentRepository
                    .Setup(r => r.GetRegistrationCountAsync(tournamentId))
                    .ReturnsAsync(16);
            }


            var result = await _sut.RegisterPlayerAsync(tournamentId, playerId);


            Assert.Equal(expectedResult, result);

           var times = expectedResult == RegistrationResult.Success ? Times.Once() : Times.Never();
            _mockNotificationService.Verify(s => s.SendRegistrationConfirmationAsync(It.IsAny<Player>()), times);
        }

    }
}
