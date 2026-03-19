using CybersportTournament.Repositories.Match;
using CybersportTournament.Repositories.Team;

namespace CybersportTournament.Services.Match;

using Entities;
using Dto;

public class MatchService : IMatchService
{
    private readonly IMatchRepository _matchRepo;
    private readonly ITeamRepository _teamRepo;

    public MatchService(IMatchRepository matchRepo, ITeamRepository teamRepo)
    {
        _matchRepo = matchRepo;
        _teamRepo = teamRepo;
    }

    public void FinishMatch(int matchId, int winnerTeamId, int duration)
    {
        var match = _matchRepo.GetById(matchId);
        if (match != null)
        {
            match.WinnerTeamId = winnerTeamId;
            match.DurationMinutes = duration;
        }
    }

    public IReadOnlyList<Match> GetTeamMatchHistory(int teamId)
    {
        return _matchRepo.GetAll()
            .Where(m => m.TeamAId == teamId || m.TeamBId == teamId)
            .ToList();
    }

    public int GetTotalWins(int teamId)
    {
        return _matchRepo.GetAll().Count(m => m.WinnerTeamId == teamId);
    }

    public IEnumerable<TeamWinRateResult> GetTopTeamsByWinRate(int limit)
    {
        var allMatches = _matchRepo.GetAll().ToList();
        var allTeams = _teamRepo.GetAll();

        return allTeams.Select(t =>
            {
                var teamMatches = allMatches.Count(m => m.TeamAId == t.Id || m.TeamBId == t.Id);
                var wins = allMatches.Count(m => m.WinnerTeamId == t.Id);
                return new TeamWinRateResult
                {
                    TeamName = t.Name,
                    WinRate = teamMatches == 0 ? 0 : (double)wins / teamMatches * 100
                };
            })
            .OrderByDescending(r => r.WinRate)
            .Take(limit);
    }

    public Match? GetMatchById(int id) => _matchRepo.GetById(id);
}