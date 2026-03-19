using CybersportTournament.Entities;

namespace CybersportTournament.Repositories;

public class TournamentRepository : ITournamentRepository
{
    private readonly Dictionary<int, Tournament> _tournaments = [];
    public void Add(Tournament tournament) => _tournaments[tournament.Id] = tournament;
    
    public Tournament? GetById(int id) => _tournaments.TryGetValue(id, out var tournament) ? tournament : null;
    
    public IReadOnlyList<Tournament> GetAll() => _tournaments.Values.ToList();
    
}