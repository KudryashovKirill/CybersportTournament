namespace CybersportTournament.Repositories.Player;

using CybersportTournament.Entities;

public class PlayerRepository : IPlayerRepository
{
    private readonly List<Player> _players = [];

    public void Add(Player team) => _players.Add(team);

    public Player? GetById(int id) => _players.FirstOrDefault(p => p.Id == id);

    public IReadOnlyList<Player> GetAll() => _players;
}