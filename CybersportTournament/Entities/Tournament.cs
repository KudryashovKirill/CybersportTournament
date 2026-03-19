namespace CybersportTournament.Entities;

public class Tournament
{
    public Tournament(int id, string name, int prize, string discipline)
    {
        Id = id;
        Name = name;
        Prize = prize;
        Discipline = discipline;
    }

    public int Id { get; }
    public string Name { get; set; } = "";

    public int Prize { get; set; }
    
    public string Discipline { get; set; } = "";
    
    public List<int> ParticipantTeamIds { get; set; } = new List<int>();
}