namespace CybersportTournament.Services.Tournament;

using Entities;
using Dto;

public interface ITournamentService
{
    void UpdatePrizePool(int tournamentId, int newAmount);

    IReadOnlyList<Tournament> GetMajorTournaments(decimal minPrize);

    decimal GetTotalPrizeByRegion(string region);

    IEnumerable<TournamentStatsResult> GetTournamentsStatistics();

    Tournament? GetTournamentById(int id);
}