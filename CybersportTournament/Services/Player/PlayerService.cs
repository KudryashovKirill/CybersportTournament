using CybersportTournament.Repositories.Player;

namespace CybersportTournament.Services.Player;

using Entities;
using Dto;

public class PlayerService : IPlayerService
{
    private readonly IPlayerRepository _playerRepo;

    public PlayerService(IPlayerRepository playerRepo)
    {
        _playerRepo = playerRepo;
    }

    public void SetPlayerTeam(int playerId, int teamId)
    {
        var player = _playerRepo.GetById(playerId);
        if (player != null) player.TeamId = teamId;
    }

    public IReadOnlyList<Player> GetPlayersByTeam(int teamId)
    {
        return _playerRepo.GetAll().Where(p => p.TeamId == teamId).ToList();
    }

    public double GetAverageKdaByTeam(int teamId)
    {
        return _playerRepo.GetAll()
            .Where(p => p.TeamId == teamId)
            .Select(p => p.KDA)
            .DefaultIfEmpty(0)
            .Average();
    }

    public IEnumerable<RoleCountResult> GetPlayersDistributionByRole()
    {
        return _playerRepo.GetAll()
            .GroupBy(p => p.Role)
            .Select(g => new RoleCountResult { Role = g.Key, Count = g.Count() });
    }

    public Player? GetPlayerById(int id) => _playerRepo.GetById(id);
}