namespace CybersportTournament.Repositories.Team;

using CybersportTournament.Entities;

public class TeamRepository : ITeamRepository
{
    private readonly Dictionary<int, Team> _teams = [];


    public void Add(Team team) => _teams[team.Id] = team;

    public Team? GetById(int id) => _teams.TryGetValue(id, out Team? team) ? team : null;

    public IReadOnlyList<Team> GetAll() => _teams.Values.ToList();
}