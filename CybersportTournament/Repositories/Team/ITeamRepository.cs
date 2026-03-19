namespace CybersportTournament.Repositories.Team;

using CybersportTournament.Entities;

public interface ITeamRepository
{
    void Add(Team team);
    Team? GetById(int id);
    IReadOnlyList<Team> GetAll();
}