using EF_Homework_3;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class DbTests
{
    private FootballDbContext GetInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<FootballDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new FootballDbContext(options);
    }

    [Fact]
    public void CanAddTeam()
    {
        using var db = GetInMemoryContext();
        db.Teams.Add(new Team { Name = "Test FC" });
        db.SaveChanges();

        Assert.Single(db.Teams);
    }

    [Fact]
    public void CanAddMatchAndCalculateGoals()
    {
        using var db = GetInMemoryContext();
        db.Matches.Add(new Match
        {
            Team1 = "A",
            Team2 = "B",
            GoalsTeam1 = 3,
            GoalsTeam2 = 1,
            GoalScorers = "Petro, Petro, Ivan",
            MatchDate = DateTime.Now
        });
        db.SaveChanges();

        var match = db.Matches.First();
        Assert.Equal(3, match.GoalsTeam1);
        Assert.Equal(2, match.GoalScorers.Split(',').Count(x => x.Trim() == "Petro"));
    }
}