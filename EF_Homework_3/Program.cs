using System.Text;
using EF_Homework_3;
using Microsoft.EntityFrameworkCore;
Console.OutputEncoding = Encoding.UTF8;
using FootballDbContext db = new();

db.Database.EnsureDeleted();
db.Database.EnsureCreated();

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