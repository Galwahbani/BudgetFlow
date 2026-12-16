using BudgetFlow.Application;
using BudgetFlow.Domain;
using BudgetFlow.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BudgetFlow.IntegrationTests;

public class SavingsGoalServiceTests
{
    private static readonly DateOnly Today = new(2026, 12, 10);

    private static SavingsGoalService CreateService(
        BudgetFlowDbContext context)
        => new(
            new SavingsGoalRepository(context),
            new ForecastService(new TransactionRepository(context)));

    private static SavingsGoalInput Input(
        string name = "Urlaub",
        int priority = 1,
        decimal target = 1800m,
        decimal initial = 450m,
        decimal rate = 200m)
        => new(name, target, initial, null,
            rate, SavingsFrequency.Monthly, priority);

    [Fact]
    public async Task ExtraSavingsDoNotHideOneCentMissingFromAnotherGoal()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        var service = CreateService(context);

        await service.CreateAsync(Input("First", 1, 100m, 130m), Today);
        await service.CreateAsync(Input("Second", 2, 1000m, 999m), Today);
        var plan = await service.GetPlanAsync(Today);
        int goalId = plan.Goals[1].Id;
        await service.AddContributionAsync(goalId, 0.99m, Today, Today);
        context.ChangeTracker.Clear();

        plan = await service.GetPlanAsync(Today);
        Assert.Equal(1129.99m, plan.Saved);
        Assert.Equal(1100m, plan.Target);
        Assert.Equal(1099.99m, plan.Covered);
        Assert.Equal(30m, plan.Surplus);
        Assert.Equal(1, plan.CompletedCount);
        Assert.Equal(1, plan.ActiveCount);
        Assert.Equal(100m, plan.Goals[0].ProgressPercent);
        Assert.Equal(0.01m, plan.Goals[1].Remaining);
        Assert.Equal(99.9m, plan.Goals[1].ProgressPercent);
        Assert.Equal(99.9m, plan.ProgressPercent);

        await service.AddContributionAsync(goalId, 0.01m, Today, Today);
        context.ChangeTracker.Clear();
        plan = await service.GetPlanAsync(Today);
        Assert.Equal(2, plan.CompletedCount);
        Assert.Equal(100m, plan.ProgressPercent);
        Assert.Equal(30m, plan.Surplus);
    }

    [Fact]
    public async Task MissingHistoryDoesNotInventCapacity()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        var service = CreateService(context);

        await service.CreateAsync(Input(), Today);

        var plan = await service.GetPlanAsync(Today);

        Assert.Null(plan.HistoricalCapacity);
        Assert.Null(plan.MonthlyCapacity);
        Assert.Null(plan.Allocated);
        Assert.Null(plan.Goals.Single().EstimatedCompletionDate);
    }

    [Fact]
    public async Task ManualBudgetIsAllocatedByPriority()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        var service = CreateService(context);

        await service.CreateAsync(Input("Urlaub", 2), Today);
        await service.CreateAsync(
            Input("iPhone", 1, 1200m, 300m, 150m), Today);

        var plan = await service.GetPlanAsync(Today, 200m);

        Assert.Equal(350m, plan.Requested);
        Assert.Equal(200m, plan.Allocated);
        Assert.Equal(150m, plan.FundingGap);
        Assert.Equal(0m, plan.Available);

        Assert.Equal("iPhone", plan.Goals[0].Name);
        Assert.Equal(150m, plan.Goals[0].Allocation);
        Assert.Equal(50m, plan.Goals[1].Allocation);
    }

    [Fact]
    public async Task HistoricalCapacityUsesCompletedMonths()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        var income = await context.Categories.SingleAsync(c => c.Id == 1);
        var expense = await context.Categories.SingleAsync(c => c.Id == 4);

        foreach (int month in new[] { 9, 10, 11 })
        {
            context.Transactions.Add(new Transaction(
                300000, new DateOnly(2026, month, 1), income));

            context.Transactions.Add(new Transaction(
                100000, new DateOnly(2026, month, 2), expense));
        }

        // Current-month income must not affect the forecast.
        context.Transactions.Add(new Transaction(
            900000, Today, income));

        await context.SaveChangesAsync();

        var service = CreateService(context);

        await service.CreateAsync(Input(), Today);

        var automatic = await service.GetPlanAsync(Today);

        Assert.Equal(2000m, automatic.HistoricalCapacity);
        Assert.Equal(2000m, automatic.MonthlyCapacity);
        Assert.Equal(200m, automatic.Allocated);

        var manual = await service.GetPlanAsync(Today, 100m);

        Assert.Equal(2000m, manual.HistoricalCapacity);
        Assert.Equal(100m, manual.MonthlyCapacity);
        Assert.Equal(100m, manual.FundingGap);
    }

    [Fact]
    public async Task ContributionLifecycleUpdatesActualSavings()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        var service = CreateService(context);

        await service.CreateAsync(
            Input("iPhone", 1, 1200m, 300m, 150m), Today);

        var goal = (await service.GetPlanAsync(Today, 600m))
            .Goals.Single();

        await service.AddContributionAsync(
            goal.Id, 150m, Today, Today);

        goal = (await service.GetPlanAsync(Today, 600m))
            .Goals.Single();

        Assert.Equal(450m, goal.Saved);

        int contributionId = goal.Contributions.Single().Id;

        await service.UpdateContributionAsync(
            goal.Id, contributionId, 200m, Today, Today);

        goal = (await service.GetPlanAsync(Today, 600m))
            .Goals.Single();

        Assert.Equal(500m, goal.Saved);
        Assert.Equal(700m, goal.Remaining);

        await service.DeleteContributionAsync(
            goal.Id, contributionId);

        goal = (await service.GetPlanAsync(Today, 600m))
            .Goals.Single();

        Assert.Equal(300m, goal.Saved);
        Assert.Empty(goal.Contributions);

        Assert.Equal(0, await context.Transactions.CountAsync());
        Assert.Equal(0, await context.Budgets.CountAsync());
    }

    [Fact]
    public async Task ContributionCannotBeEditedThroughAnotherGoal()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        var service = CreateService(context);

        await service.CreateAsync(Input("First", 1), Today);
        await service.CreateAsync(Input("Second", 2), Today);

        var goals = (await service.GetPlanAsync(Today, 600m)).Goals;

        await service.AddContributionAsync(
            goals[0].Id, 100m, Today, Today);

        goals = (await service.GetPlanAsync(Today, 600m)).Goals;

        int contributionId = goals[0].Contributions.Single().Id;

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.UpdateContributionAsync(
                goals[1].Id, contributionId, 500m, Today, Today));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.DeleteContributionAsync(
                goals[1].Id, contributionId));

        var result = await service.GetPlanAsync(Today, 600m);

        Assert.Equal(550m, result.Goals[0].Saved);
        Assert.Equal(450m, result.Goals[1].Saved);
    }

    [Fact]
    public async Task InvalidAmountsAndFutureDatesAreRejected()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        var service = CreateService(context);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync(Input(target: -100m), Today));

        await service.CreateAsync(Input(), Today);

        var goal = (await service.GetPlanAsync(Today, 600m))
            .Goals.Single();

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.AddContributionAsync(
                goal.Id, 10.123m, Today, Today));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.AddContributionAsync(
                goal.Id, 100m, Today.AddDays(1), Today));

        Assert.Equal(0, await context.SavingsContributions.CountAsync());
    }

    [Fact]
    public async Task CompletedGoalReleasesItsAllocation()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        var service = CreateService(context);

        await service.CreateAsync(
            Input("First", 1, 500m, 450m, 100m), Today);

        await service.CreateAsync(Input("Second", 2), Today);

        var plan = await service.GetPlanAsync(Today, 200m);

        Assert.Equal(50m, plan.Goals[0].Allocation);
        Assert.Equal(150m, plan.Goals[1].Allocation);

        await service.AddContributionAsync(
            plan.Goals[0].Id, 50m, Today, Today);

        plan = await service.GetPlanAsync(Today, 200m);

        Assert.True(plan.Goals[0].IsCompleted);
        Assert.Equal(0m, plan.Goals[0].Allocation);
        Assert.Equal(200m, plan.Goals[1].Allocation);
    }
}
