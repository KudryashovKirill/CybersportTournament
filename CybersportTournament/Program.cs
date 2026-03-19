using CybersportTournament.Console;
using CybersportTournament.Entities;
using CybersportTournament.Repositories;
using CybersportTournament.Repositories.Match;
using CybersportTournament.Repositories.Player;
using CybersportTournament.Repositories.Team;
using CybersportTournament.Services.Match;
using CybersportTournament.Services.Player;
using CybersportTournament.Services.Team;
using CybersportTournament.Services.Tournament;

var pRepo = new PlayerRepository();
var tRepo = new TeamRepository();
var trRepo = new TournamentRepository();
var mRepo = new MatchRepository();

IPlayerService pService = new PlayerService(pRepo);
ITeamService tService = new TeamService(tRepo, pRepo);
ITournamentService trService = new TournamentService(trRepo, tRepo);
IMatchService mService = new MatchService(mRepo, tRepo);

SeedData(pRepo, tRepo, trRepo, mRepo);

var menu = new AppMenu(pService, tService, trService, mService);
menu.Run();

static void SeedData(IPlayerRepository pr, ITeamRepository tr, ITournamentRepository trr, IMatchRepository mr)
{
    tr.Add(new Team(1, "Team Spirit", "CIS"));
    tr.Add(new Team(2, "Natus Vincere", "CIS"));
    tr.Add(new Team(3, "Team Vitality", "EU"));
    tr.Add(new Team(4, "Team Falcons", "EU"));
    tr.Add(new Team(5, "FURIA Esports", "Brazil"));
    tr.Add(new Team(6, "The MongolZ", "Asia"));

    pr.Add(new Player(1, "donk", 1, 1.45, "Entry Fragger"));
    pr.Add(new Player(2, "sh1ro", 1, 1.25, "AWPer"));
    pr.Add(new Player(3, "magixx", 1, 0.95, "IGL"));
    pr.Add(new Player(4, "tn1r", 1, 1.05, "Rifler"));
    pr.Add(new Player(5, "zon1x", 1, 1.10, "Rifler"));

    pr.Add(new Player(6, "makazze", 2, 1.15, "Rifler"));
    pr.Add(new Player(7, "w0nderful", 2, 1.20, "AWPer"));
    pr.Add(new Player(8, "Aleksib", 2, 0.88, "IGL"));
    pr.Add(new Player(9, "iM", 2, 1.02, "Rifler"));
    pr.Add(new Player(10, "b1t", 2, 1.12, "Rifler"));

    pr.Add(new Player(11, "ZywOo", 3, 1.40, "AWPer"));
    pr.Add(new Player(12, "apEX", 3, 0.90, "IGL"));
    pr.Add(new Player(13, "flameZ", 3, 1.10, "Rifler"));
    pr.Add(new Player(14, "ropz", 3, 1.18, "Rifler"));
    pr.Add(new Player(15, "mezii", 3, 1.00, "Rifler"));

    pr.Add(new Player(16, "m0nesy", 4, 1.18, "AWPer"));
    pr.Add(new Player(17, "kyxan", 4, 0.85, "IGL"));
    pr.Add(new Player(18, "Teses", 4, 1.10, "Rifler"));
    pr.Add(new Player(19, "Niko", 4, 1.02, "Entry"));
    pr.Add(new Player(20, "kyousuke", 4, 1.15, "Rifler"));

    pr.Add(new Player(21, "Fallen", 5, 1.05, "IGL"));
    pr.Add(new Player(22, "KSCERATO", 5, 1.22, "Rifler"));
    pr.Add(new Player(23, "yuurih", 5, 1.15, "Rifler"));
    pr.Add(new Player(24, "molodoy", 5, 1.08, "AWPer"));
    pr.Add(new Player(25, "YEKINDAR", 5, 1.01, "Rifler"));

    pr.Add(new Player(26, "bLitz", 6, 1.10, "IGL"));
    pr.Add(new Player(27, "Techno", 6, 1.14, "Rifler"));
    pr.Add(new Player(28, "mzinho", 6, 1.08, "Entry"));
    pr.Add(new Player(29, "cobrazera", 6, 1.05, "Rifler"));
    pr.Add(new Player(30, "910", 6, 1.07, "AWPer"));

    var t1 = new Tournament(1, "PGL Major Copenhagen", 1250000, "CS2");
    t1.ParticipantTeamIds.AddRange(new[] { 1, 2, 3, 5, 6 });
    trr.Add(t1);

    var t2 = new Tournament(2, "IEM Katowice 2026", 1000000, "CS2");
    t2.ParticipantTeamIds.AddRange(new[] { 1, 3, 4 });
    trr.Add(t2);

    var t3 = new Tournament(3, "BLAST Premier Final", 1000000, "CS2");
    t3.ParticipantTeamIds.AddRange(new[] { 1, 2, 3, 4 });
    trr.Add(t3);

    var t4 = new Tournament(4, "Perfect World Shanghai Major", 1250000, "CS2");
    t4.ParticipantTeamIds.AddRange(new[] { 1, 2, 5, 6 });
    trr.Add(t4);

    mr.Add(new Match(1, 1, 1, 2, 2, 120));
    mr.Add(new Match(2, 1, 3, 6, 3, 45));
    mr.Add(new Match(3, 2, 4, 1, 1, 90));
    mr.Add(new Match(4, 3, 2, 3, 2, 110));
    mr.Add(new Match(5, 4, 5, 6, 6, 85));
}