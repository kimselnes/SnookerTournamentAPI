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
            // Kontrollera minst 8 deltagare och jämnt antal.
            // Slumpa och para ihop spelarna.
            // Varje spelare får förekomma en gång.
            // Hantera även försök till otillåten lottning.

            if (players.Count < 8)
                throw new InvalidOperationException("Turnering måste ha minst 8 spelare registrerade!");

            if (players.Count % 2 != 0)
                throw new InvalidOperationException("Turnering måste ha ett jämnt antal spelare registrerade!");

            var shuffledPlayers = players.OrderBy(_ => _random.Next()).ToList();

            var matches = new List<Match>();
            for (int i = 0; i < shuffledPlayers.Count; i+=2)
            {
                matches.Add(new Match
                {
                    TournamentId = tournamentId,
                    Player1Id = shuffledPlayers[i].Id,
                    Player2Id = shuffledPlayers[i+1].Id
                });
            }

            return matches;
        }
    }
}
