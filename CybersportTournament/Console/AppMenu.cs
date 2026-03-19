using CybersportTournament.Services.Match;
using CybersportTournament.Services.Player;
using CybersportTournament.Services.Team;
using CybersportTournament.Services.Tournament;

namespace CybersportTournament.Console;

public class AppMenu
{
    private readonly IPlayerService _playerService;
    private readonly ITeamService _teamService;
    private readonly ITournamentService _tournamentService;
    private readonly IMatchService _matchService;

    public AppMenu(
        IPlayerService playerService,
        ITeamService teamService,
        ITournamentService tournamentService,
        IMatchService matchService)
    {
        _playerService = playerService;
        _teamService = teamService;
        _tournamentService = tournamentService;
        _matchService = matchService;
    }

    public void Run()
    {
        while (true)
        {
            PrintMenu();
            var key = System.Console.ReadLine()?.Trim() ?? "";

            if (key == "0") break;

            switch (key)
            {
                case "1": ShowPlayersByTeam(); break;
                case "2": ShowAverageKda(); break;
                case "3": ShowPlayerRoles(); break;
                case "4": ShowTeamsByRegion(); break;
                case "5": ShowRegionStats(); break;
                case "6": ShowMajorTournaments(); break;
                case "7": ShowTournamentStats(); break;
                case "8": ShowWinRates(); break;
                case "9": ShowMatchHistory(); break;
                default:
                    System.Console.WriteLine("Неизвестный пункт.");
                    break;
            }
            System.Console.WriteLine("Выход.");
        }
    }

    private void PrintMenu()
    {
        System.Console.WriteLine("--- Меню ---");
        System.Console.WriteLine("1 — Состав команды (по ID)");
        System.Console.WriteLine("2 — Средний KDA команды");
        System.Console.WriteLine("3 — Распределение ролей игроков");
        System.Console.WriteLine("4 — Команды в регионе");
        System.Console.WriteLine("5 — Статистика по регионам");
        System.Console.WriteLine("6 — Топ турниров по призовым");
        System.Console.WriteLine("7 — Команды на турнирах");
        System.Console.WriteLine("8 — Топ-3 команд по WinRate");
        System.Console.WriteLine("9 — История матчей команды");
        System.Console.WriteLine("0 — Выход");
        System.Console.Write("Выбор: ");
    }

    private void ShowPlayersByTeam()
    {
        System.Console.Write("Введите ID команды: ");
        if (int.TryParse(System.Console.ReadLine(), out int id))
        {
            var players = _playerService.GetPlayersByTeam(id);
            System.Console.WriteLine($"Игроки команды #{id}:");
            foreach (var p in players)
                System.Console.WriteLine($"  {p.NickName} — Роль: {p.Role}, KDA: {p.KDA}");
        }
    }

    private void ShowAverageKda()
    {
        System.Console.Write("Введите ID команды: ");
        if (int.TryParse(System.Console.ReadLine(), out int id))
        {
            var avg = _playerService.GetAverageKdaByTeam(id);
            System.Console.WriteLine($"Средний KDA команды: {avg:F2}");
        }
    }

    private void ShowPlayerRoles()
    {
        System.Console.WriteLine("Распределение по ролям:");
        foreach (var item in _playerService.GetPlayersDistributionByRole())
            System.Console.WriteLine($"  {item.Role}: {item.Count} чел.");
    }

    private void ShowTeamsByRegion()
    {
        System.Console.Write("Введите регион (EU, NA, CIS): ");
        var region = System.Console.ReadLine() ?? "";
        var teams = _teamService.GetTeamsByRegion(region);
        foreach (var t in teams)
            System.Console.WriteLine($"  ID: {t.Id} | {t.Name}");
    }

    private void ShowRegionStats()
    {
        System.Console.WriteLine("Команд в регионах:");
        foreach (var stat in _teamService.GetRegionStatistics())
            System.Console.WriteLine($"  {stat.Region}: {stat.TeamsCount}");
    }

    private void ShowMajorTournaments()
    {
        System.Console.Write("Мин. призовой фонд: ");
        if (decimal.TryParse(System.Console.ReadLine(), out decimal prize))
        {
            var list = _tournamentService.GetMajorTournaments(prize);
            foreach (var t in list)
                System.Console.WriteLine($"  {t.Name}: {t.Prize}$");
        }
    }

    private void ShowTournamentStats()
    {
        System.Console.WriteLine("Участники турниров:");
        foreach (var item in _tournamentService.GetTournamentsStatistics())
            System.Console.WriteLine($"  {item.TournamentName}: {item.TeamsCount} команд");
    }

    private void ShowWinRates()
    {
        System.Console.WriteLine("Топ-3 по проценту побед:");
        foreach (var item in _matchService.GetTopTeamsByWinRate(3))
            System.Console.WriteLine($"  {item.TeamName}: {item.WinRate:F1}% побед");
    }

    private void ShowMatchHistory()
    {
        System.Console.Write("Введите ID команды: ");
        if (int.TryParse(System.Console.ReadLine(), out int id))
        {
            var matches = _matchService.GetTeamMatchHistory(id);
            foreach (var m in matches)
            {
                string result = m.WinnerTeamId == id ? "Победа" : "Поражение";
                System.Console.WriteLine($"  Матч #{m.Id}: {result} ({m.DurationMinutes} мин)");
            }
        }
    }
}