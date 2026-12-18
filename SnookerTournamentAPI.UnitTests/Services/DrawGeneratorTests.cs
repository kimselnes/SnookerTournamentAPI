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


        // public List<Match> GenerateMatches(int tournamentId, List<Player> players)

        // TODO KRAV-07:
        // Kontrollera minst 8 deltagare och jämnt antal. AVKLARAT.
        // Slumpa och para ihop spelarna.
        // Varje spelare får förekomma en gång.
        // Hantera även försök till otillåten lottning.

        [Fact]
        public void GenerateMatches_SevenPlayers_ThrowsInvalidOperationException()
        {
            var players = Enumerable.Range(1, 7)
                .Select(id => new Player { Id = id }).ToList();


            var exception = 
                Assert.Throws<InvalidOperationException>(
                () => _sut.GenerateMatches(1, players));
            Assert.Contains("8 spelare", exception.Message);
            //Assert.Equal("Turnering måste ha minst 8 spelare registrerade!", exception.Message);
        }

        //[Fact]
        public void GenerateMatches_EightPlayers_ReturnsListOfMatches() // låtsas... ThrowsNotImplementedException()
        {
            var players = Enumerable.Range(1, 8)
                .Select(id => new Player { Id = id }).ToList();


            Assert.Throws<NotImplementedException>( () => _sut.GenerateMatches(1, players));            
        }

        [Fact]
        public void GenerateMatches_UnevenNumberOfPlayers_ThrowsInvalidOperationException()
        {
            var players = Enumerable.Range(1, 9)
                .Select(id => new Player { Id = id }).ToList();


            var exception =
                Assert.Throws<InvalidOperationException>(
                () => _sut.GenerateMatches(1, players));
            Assert.Contains("jämnt antal spelare", exception.Message);
        }

        [Fact]
        public void GenerateMatches_EightPlayers_CreatesFourMatchesWithEachPlayerOnce()
        {
            var players = Enumerable.Range(1, 8)
                .Select(id => new Player { Id = id }).ToList();

            var matches = _sut.GenerateMatches(1, players);

            var idsInDraw = matches
                .SelectMany(m => new[] { m.Player1Id, m.Player2Id })
                .ToList();

            Assert.Equal(players.Count / 2, matches.Count);
            Assert.Equal(8, idsInDraw.Count);
            Assert.Equal(8, idsInDraw.Distinct().Count());            
        }
    }
}
