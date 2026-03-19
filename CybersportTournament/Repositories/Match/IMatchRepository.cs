namespace CybersportTournament.Repositories.Match;

using Entities;

public interface IMatchRepository
{
    void Add(Match match);
    Match? GetById(int id);
    IReadOnlyList<Match> GetAll();
}