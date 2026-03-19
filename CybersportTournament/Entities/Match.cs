namespace CybersportTournament.Entities;

public class Match
{
    public Match(int id, int teamAId, int tournamentId, int teamBId, int winnerTeamId, int durationMinutes)
    {
        Id = id;
        TeamAId = teamAId;
        TournamentId = tournamentId;
        TeamBId = teamBId;
        WinnerTeamId = winnerTeamId;
        DurationMinutes = durationMinutes;
    }

    public int Id { get; set; }
    public int TeamAId { get; set; }
    public int TournamentId { get; set; }
    public int TeamBId { get; set; }
    public int WinnerTeamId { get; set; }
    public int DurationMinutes { get; set; }
}