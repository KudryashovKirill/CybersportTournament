using CybersportTournament.Entities;

namespace CybersportTournament.Repositories;

public interface ITournamentRepository
{
    void Add(Tournament tournament);
    Tournament? GetById(int id);
    IReadOnlyList<Tournament> GetAll();
}