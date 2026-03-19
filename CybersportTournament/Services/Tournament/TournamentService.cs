using CybersportTournament.Repositories;
using CybersportTournament.Repositories.Team;

namespace CybersportTournament.Services.Tournament;

using Entities;
using Dto;

public class TournamentService : ITournamentService
{
    private readonly ITournamentRepository _tourneyRepo;
    private readonly ITeamRepository _teamRepo;

    public TournamentService(ITournamentRepository tourneyRepo, ITeamRepository teamRepo)
    {
        _tourneyRepo = tourneyRepo;
        _teamRepo = teamRepo;
    }

    public void UpdatePrizePool(int tournamentId, int newAmount)
    {
        var tourney = _tourneyRepo.GetById(tournamentId);
        if (tourney != null) tourney.Prize = newAmount;
    }

    public IReadOnlyList<Tournament> GetMajorTournaments(decimal minPrize)
    {
        return _tourneyRepo.GetAll()
            .Where(t => t.Prize >= minPrize)
            .OrderByDescending(t => t.Prize)
            .ToList();
    }

    public decimal GetTotalPrizeByRegion(string region)
    {
        var teamIdsInRegion = _teamRepo.GetAll()
            .Where(t => t.Region == region)
            .Select(t => t.Id)
            .ToList();

        return _tourneyRepo.GetAll()
            .Where(t => t.ParticipantTeamIds.Any(id => teamIdsInRegion.Contains(id)))
            .Sum(t => t.Prize);
    }

    public IEnumerable<TournamentStatsResult> GetTournamentsStatistics()
    {
        return _tourneyRepo.GetAll()
            .Select(t => new TournamentStatsResult
            {
                TournamentName = t.Name,
                TeamsCount = t.ParticipantTeamIds.Count
            });
    }

    public Tournament? GetTournamentById(int id) => _tourneyRepo.GetById(id);
}