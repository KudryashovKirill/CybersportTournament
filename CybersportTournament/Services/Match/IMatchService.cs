namespace CybersportTournament.Services.Match;
using Entities;
using Dto;
public interface IMatchService
{
    void FinishMatch(int matchId, int winnerTeamId, int duration);
    
    IReadOnlyList<Match> GetTeamMatchHistory(int teamId);
    
    int GetTotalWins(int teamId);
    
    IEnumerable<TeamWinRateResult> GetTopTeamsByWinRate(int limit);
    
    Match? GetMatchById(int id);
}