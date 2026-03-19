namespace CybersportTournament.Services.Player;
using Dto;
using Entities;
public interface IPlayerService
{
    void SetPlayerTeam(int playerId, int teamId);
    
    IReadOnlyList<Player> GetPlayersByTeam(int teamId);
    
    double GetAverageKdaByTeam(int teamId);
    
    IEnumerable<RoleCountResult> GetPlayersDistributionByRole();
    
    Player? GetPlayerById(int id);
}