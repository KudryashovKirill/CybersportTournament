namespace CybersportTournament.Repositories.Match;

using Entities;

public class MatchRepository : IMatchRepository
{
    private readonly List<Match> _matches = [];

    public void Add(Match match) => _matches.Add(match);

    public Match? GetById(int id) => _matches.FirstOrDefault(m => m.Id == id);

    public IReadOnlyList<Match> GetAll() => _matches;
}