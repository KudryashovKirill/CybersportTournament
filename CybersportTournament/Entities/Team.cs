namespace CybersportTournament.Entities;

public class Team
{
    public Team(int id, string name, string region)
    {
        Id = id;
        Name = name;
        Region = region;
    }

    public Team()
    {
    }

    public int Id { get;}
    public string Name { get; set; } = "";
    public string Region { get; set; } = "";
}