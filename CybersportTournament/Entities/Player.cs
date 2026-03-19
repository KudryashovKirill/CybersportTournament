namespace CybersportTournament.Entities;

public class Player
{
    public Player(int id, string nickName, int teamId, double kda, string role)
    {
        Id = id;
        NickName = nickName;
        TeamId = teamId;
        KDA = kda;
        Role = role;
    }

    public int Id { get;}
    public string NickName { get; set; } = "";
    public int TeamId{get;set;}
    public double KDA { get; set; }
    
    public string Role { get; set; } = "";
}