using Moq;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Services;
using System.Numerics;

namespace SnookerTournamentAPI.UnitTests.Services
{
    public class DrawGeneratorTests
    {
        private readonly DrawGenerator _sut;

        public DrawGeneratorTests()
        {
            _sut = new DrawGenerator(new Random(42));
        }


        [Fact]
        public void GenerateMatches_SevenPlayers_ThrowsInvalidOperationException()
        {
            var players = Enumerable.Range(1, 7)
                .Select(id => new Player { Id = id }).ToList();


            var exception = 
                Assert.Throws<InvalidOperationException>(
                () => _sut.GenerateMatches(1, players));
            Assert.Contains("8 spelare", exception.Message);
        }


        [Fact]
        public void GenerateMatches_NinePlayers_ThrowsInvalidOperationException()
        {
            var players = Enumerable.Range(1, 9)
                .Select(id => new Player { Id = id }).ToList();


            var exception =
                Assert.Throws<InvalidOperationException>(
                () => _sut.GenerateMatches(1, players));
            Assert.Contains("jämnt antal spelare", exception.Message);
        }


        [Theory]
        [InlineData(8)]
        [InlineData(16)]
        public void GenerateMatches_ListOfPlayers_CreatesMatchesWithEachPlayerOnce(int numberOfPlayers)
        {
            var players = Enumerable.Range(1, numberOfPlayers)
                .Select(id => new Player { Id = id }).ToList();

            var matches = _sut.GenerateMatches(1, players);

            var idsInDraw = matches
                .SelectMany(m => new[] { m.Player1Id, m.Player2Id })
                .ToList();

            Assert.Equal(numberOfPlayers / 2, matches.Count);
            Assert.Equal(numberOfPlayers, idsInDraw.Count);
            Assert.Equal(numberOfPlayers, idsInDraw.Distinct().Count());
        }

        [Fact]
        public void GenerateMatches_DifferentCalls_ProduceDifferentPairings()
        {
            var players = Enumerable.Range(1, 8)
                .Select(id => new Player { Id = id }).ToList();

            var pairingsA = new DrawGenerator(new Random(1))
                .GenerateMatches(1, players)
                .Select(m => (m.Player1Id, m.Player2Id));

            var pairingsB = new DrawGenerator(new Random(2))
                .GenerateMatches(1, players)
                .Select(m => (m.Player1Id, m.Player2Id));

            Assert.NotEqual(pairingsA, pairingsB);
        }
    }
}
