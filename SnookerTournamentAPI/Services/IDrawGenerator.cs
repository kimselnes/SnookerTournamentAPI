using SnookerTournamentAPI.Models;

namespace SnookerTournamentAPI.Services
{
    public interface IDrawGenerator
    {
        public List<Match> GenerateMatches(int tournamentId, List<Player> players);
    }
}
