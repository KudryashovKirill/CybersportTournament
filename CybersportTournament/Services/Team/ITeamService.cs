namespace CybersportTournament.Services.Team;
using Entities;
using Dto;
public interface ITeamService
{
    void UpdateTeamInfo(int teamId, string newName, string newRegion);
    
    IReadOnlyList<Team> GetTeamsByRegion(string region);
    
    int GetTotalPlayersCount(int teamId);
    
    IEnumerable<RegionStatsResult> GetRegionStatistics();
    
    Team? GetTeamById(int id);
}