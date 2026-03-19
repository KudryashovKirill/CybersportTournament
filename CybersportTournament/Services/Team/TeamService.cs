using CybersportTournament.Repositories.Player;
using CybersportTournament.Repositories.Team;

namespace CybersportTournament.Services.Team;

using Entities;
using Dto;

public class TeamService : ITeamService
{
    private readonly ITeamRepository _teamRepo;
    private readonly IPlayerRepository _playerRepo;

    public TeamService(ITeamRepository teamRepo, IPlayerRepository playerRepo)
    {
        _teamRepo = teamRepo;
        _playerRepo = playerRepo;
    }

    public void UpdateTeamInfo(int teamId, string newName, string newRegion)
    {
        var team = _teamRepo.GetById(teamId);
        if (team != null)
        {
            team.Name = newName;
            team.Region = newRegion;
        }
    }

    public IReadOnlyList<Team> GetTeamsByRegion(string region)
    {
        return _teamRepo.GetAll().Where(t => t.Region == region).ToList();
    }

    public int GetTotalPlayersCount(int teamId)
    {
        return _playerRepo.GetAll().Count(p => p.TeamId == teamId);
    }

    public IEnumerable<RegionStatsResult> GetRegionStatistics()
    {
        return _teamRepo.GetAll()
            .GroupBy(t => t.Region)
            .Select(g => new RegionStatsResult { Region = g.Key, TeamsCount = g.Count() });
    }

    public Team? GetTeamById(int id) => _teamRepo.GetById(id);
}