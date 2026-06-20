using System.Text;
using EF_Homework_3;
using Microsoft.EntityFrameworkCore;
Console.OutputEncoding = Encoding.UTF8;
using FootballDbContext db = new();


if (!db.Teams.Any())
{
    Team real = new() { Name = "Real Madrid" };
    Team barca = new() { Name = "Barcelona" };
    Team atletico = new() { Name = "Atletico Madrid" };

    db.Teams.AddRange(real, barca, atletico);
    db.SaveChanges();

    db.Players.AddRange(
        new Player
        {
            FullName = "Jude Bellingham",
            Country = "England",
            Number = 5,
            Position = "Midfielder",
            TeamId = real.Id
        },
        new Player
        {
            FullName = "Vinicius Junior",
            Country = "Brazil",
            Number = 7,
            Position = "Forward",
            TeamId = real.Id
        },
        new Player
        {
            FullName = "Robert Lewandowski",
            Country = "Poland",
            Number = 9,
            Position = "Forward",
            TeamId = barca.Id
        },
        new Player
        {
            FullName = "Pedri",
            Country = "Spain",
            Number = 8,
            Position = "Midfielder",
            TeamId = barca.Id
        }
    );

    db.Matches.AddRange(
        new Match
        {
            Team1 = "Real Madrid",
            Team2 = "Barcelona",
            GoalsTeam1 = 3,
            GoalsTeam2 = 1,
            GoalScorers = "Bellingham, Vinicius, Vinicius, Lewandowski",
            MatchDate = new DateTime(2025, 5, 10)
        },
        new Match
        {
            Team1 = "Barcelona",
            Team2 = "Atletico Madrid",
            GoalsTeam1 = 2,
            GoalsTeam2 = 2,
            GoalScorers = "Lewandowski, Pedri",
            MatchDate = new DateTime(2025, 5, 15)
        }
    );

    db.SaveChanges();
}

Console.WriteLine("Різниця забитих і пропущених голів");

var matches = db.Matches.ToList();

foreach (var team in db.Teams.ToList())
{
    int scored =
        matches.Where(m => m.Team1 == team.Name).Sum(m => m.GoalsTeam1) +
        matches.Where(m => m.Team2 == team.Name).Sum(m => m.GoalsTeam2);

    int conceded =
        matches.Where(m => m.Team1 == team.Name).Sum(m => m.GoalsTeam2) +
        matches.Where(m => m.Team2 == team.Name).Sum(m => m.GoalsTeam1);

    Console.WriteLine($"{team.Name}: {scored - conceded}");
}

Console.WriteLine("\nПовна інформація про матчі");

foreach (var match in db.Matches)
{
    Console.WriteLine(
        $"{match.Team1} {match.GoalsTeam1}:{match.GoalsTeam2} {match.Team2} | {match.MatchDate:d} | {match.GoalScorers}");
}

Console.WriteLine("\nМатчі за дату 10.05.2025");

foreach (var match in db.Matches.Where(m =>
             m.MatchDate.Date ==
             new DateTime(2025, 5, 10)))
{
    Console.WriteLine($"{match.Team1} - {match.Team2}");
}

Console.WriteLine("\nМатчі Real Madrid");

foreach (var match in db.Matches.Where(m =>
             m.Team1 == "Real Madrid" ||
             m.Team2 == "Real Madrid"))
{
    Console.WriteLine($"{match.Team1} - {match.Team2}");
}

Console.WriteLine("\nГравці які забивали 10.05.2025");

foreach (var match in db.Matches.Where(m =>
             m.MatchDate.Date ==
             new DateTime(2025, 5, 10)))
{
    Console.WriteLine(match.GoalScorers);
}

var newMatch = new Match
{
    Team1 = "Real Madrid",
    Team2 = "Atletico Madrid",
    GoalsTeam1 = 2,
    GoalsTeam2 = 0,
    GoalScorers = "Vinicius, Bellingham",
    MatchDate = new DateTime(2025, 5, 20)
};

bool exists = db.Matches.Any(m =>
    m.Team1 == newMatch.Team1 &&
    m.Team2 == newMatch.Team2 &&
    m.MatchDate == newMatch.MatchDate);

if (!exists)
{
    db.Matches.Add(newMatch);
    db.SaveChanges();
}

var matchForUpdate = db.Matches.FirstOrDefault(m =>
    m.Team1 == "Real Madrid" &&
    m.Team2 == "Atletico Madrid");

if (matchForUpdate != null)
{
    matchForUpdate.GoalsTeam1 = 4;
    matchForUpdate.GoalsTeam2 = 1;
    matchForUpdate.GoalScorers = "Vinicius, Vinicius, Bellingham, Rodrygo";

    db.SaveChanges();
}

var matchForDelete = db.Matches.FirstOrDefault(m =>
    m.Team1 == "Real Madrid" &&
    m.Team2 == "Atletico Madrid" &&
    m.MatchDate == new DateTime(2025, 5, 20));

if (matchForDelete != null)
{
    Console.WriteLine("Видалити матч? y/n");

    if (Console.ReadLine()?.ToLower() == "y")
    {
        db.Matches.Remove(matchForDelete);
        db.SaveChanges();
    }
}


Console.WriteLine("\n=== Завдання 1: Виклик процедури — додаємо 5 випадкових матчів ===");
db.Database.ExecuteSqlRaw("EXEC FillRandomMatches @p0", 5);
Console.WriteLine("Готово, перевір таблицю Matches.");


void TopScorers()
{
    var allMatches = db.Matches.ToList();

    var scorerCounts = allMatches
        .SelectMany(m => m.GoalScorers.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        .GroupBy(name => name)
        .Select(g => new { Name = g.Key, Goals = g.Count() })
        .OrderByDescending(x => x.Goals)
        .ToList();

    Console.WriteLine("\nТоп-3 бомбардири усього чемпіонату:");
    foreach (var s in scorerCounts.Take(3))
        Console.WriteLine($"{s.Name} - {s.Goals} голів");

    Console.WriteLine("\nНайкращий бомбардир усього чемпіонату:");
    var best = scorerCounts.FirstOrDefault();
    if (best != null) Console.WriteLine($"{best.Name} - {best.Goals} голів");
}

void TopScorersByTeam(string teamName)
{
    var teamMatches = db.Matches
        .Where(m => m.Team1 == teamName || m.Team2 == teamName)
        .ToList();

    var scorerCounts = teamMatches
        .SelectMany(m => m.GoalScorers.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        .GroupBy(name => name)
        .Select(g => new { Name = g.Key, Goals = g.Count() })
        .OrderByDescending(x => x.Goals)
        .ToList();

    Console.WriteLine($"\nТоп-3 бомбардири команди {teamName}:");
    foreach (var s in scorerCounts.Take(3))
        Console.WriteLine($"{s.Name} - {s.Goals} голів");

    Console.WriteLine($"\nНайкращий бомбардир команди {teamName}:");
    var best = scorerCounts.FirstOrDefault();
    if (best != null) Console.WriteLine($"{best.Name} - {best.Goals} голів");
}

Console.WriteLine("\n=== Завдання 2: Бомбардири ===");
TopScorers();
TopScorersByTeam("Real Madrid");


void TeamsByGoals()
{
    var matches = db.Matches.ToList();
    var teams = db.Teams.ToList();

    var stats = teams.Select(team => new
    {
        team.Name,
        Scored = matches.Where(m => m.Team1 == team.Name).Sum(m => m.GoalsTeam1) +
                 matches.Where(m => m.Team2 == team.Name).Sum(m => m.GoalsTeam2),
        Conceded = matches.Where(m => m.Team1 == team.Name).Sum(m => m.GoalsTeam2) +
                   matches.Where(m => m.Team2 == team.Name).Sum(m => m.GoalsTeam1)
    }).ToList();

    Console.WriteLine("\nТоп-3 команди за забитими голами:");
    foreach (var t in stats.OrderByDescending(t => t.Scored).Take(3))
        Console.WriteLine($"{t.Name} - {t.Scored} голів");

    Console.WriteLine("\nКоманда з найбільшою кількістю забитих голів:");
    var topScorer = stats.OrderByDescending(t => t.Scored).FirstOrDefault();
    if (topScorer != null) Console.WriteLine($"{topScorer.Name} - {topScorer.Scored} голів");

    Console.WriteLine("\nТоп-3 команди з найменшою кількістю пропущених голів:");
    foreach (var t in stats.OrderBy(t => t.Conceded).Take(3))
        Console.WriteLine($"{t.Name} - {t.Conceded} пропущено");

    Console.WriteLine("\nКоманда з найменшою кількістю пропущених голів:");
    var bestDefense = stats.OrderBy(t => t.Conceded).FirstOrDefault();
    if (bestDefense != null) Console.WriteLine($"{bestDefense.Name} - {bestDefense.Conceded} пропущено");
}

Console.WriteLine("\n=== Завдання 3: Команди за голами ===");
TeamsByGoals();


void TeamsByPoints()
{
    var matches = db.Matches.ToList();
    var teams = db.Teams.ToList();

    var stats = teams.Select(team =>
    {
        int points = 0;

        foreach (var m in matches)
        {
            if (m.Team1 == team.Name)
            {
                if (m.GoalsTeam1 > m.GoalsTeam2) points += 3;
                else if (m.GoalsTeam1 == m.GoalsTeam2) points += 1;
            }
            else if (m.Team2 == team.Name)
            {
                if (m.GoalsTeam2 > m.GoalsTeam1) points += 3;
                else if (m.GoalsTeam1 == m.GoalsTeam2) points += 1;
            }
        }

        return new { team.Name, Points = points };
    }).ToList();

    Console.WriteLine("\nТоп-3 команди за очками:");
    foreach (var t in stats.OrderByDescending(t => t.Points).Take(3))
        Console.WriteLine($"{t.Name} - {t.Points} очок");

    Console.WriteLine("\nКоманда з найбільшою кількістю очок:");
    var best = stats.OrderByDescending(t => t.Points).FirstOrDefault();
    if (best != null) Console.WriteLine($"{best.Name} - {best.Points} очок");

    Console.WriteLine("\nТоп-3 команди з найменшою кількістю очок:");
    foreach (var t in stats.OrderBy(t => t.Points).Take(3))
        Console.WriteLine($"{t.Name} - {t.Points} очок");

    Console.WriteLine("\nКоманда з найменшою кількістю очок:");
    var worst = stats.OrderBy(t => t.Points).FirstOrDefault();
    if (worst != null) Console.WriteLine($"{worst.Name} - {worst.Points} очок");
}

Console.WriteLine("\n=== Завдання 4: Очки команд ===");
TeamsByPoints();