namespace CybersportTournament.Repositories.Player;

using CybersportTournament.Entities;

public interface IPlayerRepository
{
    void Add(Player player);
    Player? GetById(int id);
    IReadOnlyList<Player> GetAll();
}