using BudgetFlow.Domain;
using Xunit;

namespace BudgetFlow.UnitTests;

public class SavingsGoalTests
{
    private static readonly DateOnly Today = new(2026, 12, 10);

    private static SavingsGoal CreateGoal()
        => new("iPhone", 120000, 30000, Today,
            Today.AddMonths(6), 15000, SavingsFrequency.Monthly, 1);

    [Fact]
    public void ContributionsIncreaseSavings()
    {
        var goal = CreateGoal();

        goal.AddContribution(15000, Today, Today);
        goal.AddContribution(15000, Today, Today);

        Assert.Equal(60000L, goal.SavedCents);
        Assert.Equal(60000L, goal.RemainingCents);
        Assert.False(goal.IsCompleted);
    }

    [Theory]
    [InlineData(90000L, 120000L)]
    [InlineData(100000L, 130000L)]
    public void CompletedGoalPreservesActualSavings(long amount, long saved)
    {
        var goal = CreateGoal();
        goal.AddContribution(amount, Today, Today);

        Assert.True(goal.IsCompleted);
        Assert.Equal(saved, goal.SavedCents);
        Assert.Equal(0L, goal.RemainingCents);
    }

    [Theory]
    [InlineData(0L)]
    [InlineData(-100L)]
    public void InvalidContributionIsRejected(long amount)
    {
        var goal = CreateGoal();

        Assert.Throws<ArgumentException>(() =>
            goal.AddContribution(amount, Today, Today));

        Assert.Empty(goal.Contributions);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void InvalidContributionDateIsRejected(int days)
    {
        var goal = CreateGoal();

        Assert.Throws<ArgumentException>(() =>
            goal.AddContribution(15000, Today.AddDays(days), Today));
    }

    [Fact]
    public void InvalidTargetIsRejected()
    {
        Assert.Throws<ArgumentException>(() =>
            new SavingsGoal("Test", 0, 0, Today, null,
                10000, SavingsFrequency.Monthly, 1));
    }

    [Fact]
    public void NegativeInitialSavingsAreRejected()
    {
        Assert.Throws<ArgumentException>(() =>
            new SavingsGoal("Test", 120000, -100, Today, null,
                10000, SavingsFrequency.Monthly, 1));
    }

    [Fact]
    public void InvalidDeadlineIsRejected()
    {
        Assert.Throws<ArgumentException>(() =>
            new SavingsGoal("Test", 120000, 0, Today, Today.AddDays(-1),
                10000, SavingsFrequency.Monthly, 1));
    }

    [Fact]
    public void InvalidPriorityIsRejected()
    {
        Assert.Throws<ArgumentException>(() =>
            new SavingsGoal("Test", 120000, 0, Today, null,
                10000, SavingsFrequency.Monthly, 0));
    }

    [Fact]
    public void OptionalDeadlineAndZeroRateAreSupported()
    {
        var goal = new SavingsGoal("Test", 120000, 0, Today, null,
            0, SavingsFrequency.Monthly, 1);

        Assert.Equal(0L, goal.RateCents);
        Assert.Null(goal.TargetDate);
    }
}
