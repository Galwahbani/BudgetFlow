using BudgetFlow.Domain;
using BudgetFlow.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BudgetFlow.IntegrationTests;

public class SavingsGoalPersistenceTests
{
    private static readonly DateOnly Today = new(2026, 12, 10);

    private static SavingsGoal CreateGoal(int priority = 1)
        => new("Urlaub", 180000, 45000, Today,
            Today.AddMonths(9), 20000, SavingsFrequency.Monthly, priority);

    [Fact]
    public async Task GoalAndContributionsArePersisted()
    {
        using var database = new TestDatabase();
        int id;

        using (var context = database.CreateContext())
        {
            var goal = CreateGoal();
            goal.AddContribution(15000, Today, Today);

            await new SavingsGoalRepository(context).AddAsync(goal);
            id = goal.Id;
        }

        using var verify = database.CreateContext();
        var saved = await new SavingsGoalRepository(verify).GetAsync(id);

        Assert.NotNull(saved);
        Assert.Equal(60000L, saved.SavedCents);
        Assert.Single(saved.Contributions);
    }

    [Fact]
    public async Task ContributionCanBeAddedEditedAndRemoved()
    {
        using var database = new TestDatabase();
        int id;
        int contributionId;

        using (var context = database.CreateContext())
        {
            var repo = new SavingsGoalRepository(context);
            var goal = CreateGoal();

            await repo.AddAsync(goal);
            id = goal.Id;

            var contribution = goal.AddContribution(15000, Today, Today);
            await repo.SaveAsync();

            contributionId = contribution.Id;
            Assert.True(contributionId > 0);
        }

        using (var context = database.CreateContext())
        {
            var repo = new SavingsGoalRepository(context);
            var goal = await repo.GetAsync(id);

            Assert.NotNull(goal);
            goal.UpdateContribution(contributionId, 25000, Today, Today);
            await repo.SaveAsync();
        }

        using (var context = database.CreateContext())
        {
            var repo = new SavingsGoalRepository(context);
            var goal = await repo.GetAsync(id);

            Assert.NotNull(goal);
            Assert.Equal(70000L, goal.SavedCents);

            goal.RemoveContribution(contributionId);
            await repo.SaveAsync();
        }

        using var verify = database.CreateContext();
        var result = await new SavingsGoalRepository(verify).GetAsync(id);

        Assert.NotNull(result);
        Assert.Equal(45000L, result.SavedCents);
        Assert.Empty(result.Contributions);
        Assert.Empty(await verify.SavingsContributions.ToListAsync());
    }

    [Fact]
    public async Task GoalCanBeUpdated()
    {
        using var database = new TestDatabase();
        int id;

        using (var context = database.CreateContext())
        {
            var repo = new SavingsGoalRepository(context);
            var goal = CreateGoal();

            await repo.AddAsync(goal);
            id = goal.Id;

            goal.Update("Reise", 200000, 50000, Today.AddMonths(12),
                10000, SavingsFrequency.Weekly, 2);

            await repo.SaveAsync();
        }

        using var verify = database.CreateContext();
        var saved = await new SavingsGoalRepository(verify).GetAsync(id);

        Assert.NotNull(saved);
        Assert.Equal("Reise", saved.Name);
        Assert.Equal(200000L, saved.TargetCents);
        Assert.Equal(50000L, saved.InitialCents);
        Assert.Equal(10000L, saved.RateCents);
        Assert.Equal(SavingsFrequency.Weekly, saved.Frequency);
        Assert.Equal(2, saved.Priority);
    }

    [Fact]
    public async Task GoalsAreSortedByPriority()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        var repo = new SavingsGoalRepository(context);

        await repo.AddAsync(CreateGoal(3));
        await repo.AddAsync(CreateGoal(1));
        await repo.AddAsync(CreateGoal(2));

        var goals = await repo.ListAsync();

        Assert.Equal(new[] { 1, 2, 3 },
            goals.Select(g => g.Priority).ToArray());
    }

    [Fact]
    public async Task GoalDeletionRemovesContributions()
    {
        using var database = new TestDatabase();
        int id;

        using (var context = database.CreateContext())
        {
            var repo = new SavingsGoalRepository(context);
            var goal = CreateGoal();
            goal.AddContribution(10000, Today, Today);

            await repo.AddAsync(goal);
            id = goal.Id;
        }

        using (var context = database.CreateContext())
        {
            var repo = new SavingsGoalRepository(context);
            var goal = await repo.GetAsync(id);

            Assert.NotNull(goal);
            await repo.DeleteAsync(goal);
        }

        using var verify = database.CreateContext();

        Assert.Empty(await verify.SavingsGoals.ToListAsync());
        Assert.Empty(await verify.SavingsContributions.ToListAsync());
    }

    [Fact]
    public async Task SavingsDoNotCreateTransactions()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        var goal = CreateGoal();
        goal.AddContribution(15000, Today, Today);

        await new SavingsGoalRepository(context).AddAsync(goal);

        Assert.Equal(0, await context.Transactions.CountAsync());
        Assert.Equal(0, await context.Budgets.CountAsync());
        Assert.Equal(9, await context.Categories.CountAsync());
    }
}
