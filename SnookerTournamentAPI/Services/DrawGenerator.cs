using SnookerTournamentAPI.Models;

namespace SnookerTournamentAPI.Services
{
    public class DrawGenerator : IDrawGenerator
    {
        private readonly Random _random;
        public DrawGenerator(Random random)
        {
            _random = random;
        }

        public List<Match> GenerateMatches(int tournamentId, List<Player> players)
        {
            // TODO KRAV-07:

            // Kontrollera minst 8 deltagare
            // THROW EXCEPTION
            if (players.Count < 8)
                throw new InvalidOperationException("Turnering måste ha minst 8 spelare registrerade!");

            // och jämnt antal.
            // THROW EXCEPTION
            if (players.Count % 2 != 0)
                throw new InvalidOperationException("Turnering måste ha ett jämnt antal spelare registrerade!");

            // Slumpa och para ihop spelarna, Varje spelare får förekomma en gång.
            //players = players.OrderBy(_ => Random.Shared.Next()).ToList();

            // Hantera även försök till otillåten lottning.

            throw new NotImplementedException();
        }
    }
}
