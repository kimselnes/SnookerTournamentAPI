using Moq;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;

namespace SnookerTournamentAPI.UnitTests.Services
{
    public class PlayerServiceTests
    {
        private readonly Mock<IPlayerRepository> _mockRepository;
        private readonly PlayerService _sut;
        public PlayerServiceTests()
        {
            _mockRepository = new Mock<IPlayerRepository>();
            _sut = new PlayerService(_mockRepository.Object);
        }

        [Fact]
        public async Task CreateAsync_DuplicateEmail_ThrowsInvalidOperationException()
        {
            string email = "test@example.com";

            _mockRepository
                .Setup(r => r.EmailExistsAsync(email))
                .ReturnsAsync(true);

            var player = new Player
            {
                Email = email
            };


            await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.CreateAsync(player));
            _mockRepository.Verify(r => r.AddAsync(It.IsAny<Player>()), Times.Never);
        }

        [Fact]
        public async Task CreateAsync_UniqueEmail_CallsAddAsyncOnce()
        {
            _mockRepository
                .Setup(r => r.EmailExistsAsync(It.IsAny<string>()))
                .ReturnsAsync(false);

            var player = new Player
            {
                Email = "test@example.com"
            };

            var result = await _sut.CreateAsync(player);

            Assert.Same(player, result);
            _mockRepository.Verify(r => r.AddAsync(player), Times.Once);
        }

        //        KRAV-04 – Dubbelanmälan
        // Samma spelare får endast vara anmäld en gång till samma turnering.
        // Ett försök att anmäla samma spelare igen ska nekas.

    }
}
