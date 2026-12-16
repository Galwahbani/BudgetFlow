using BudgetFlow.Domain;
using Xunit;

namespace BudgetFlow.UnitTests;

public class SavingsCalculatorTests
{
    private static readonly DateOnly Today = new(2026, 12, 10);

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(12_346, 100_000, 123)]
    [InlineData(12_350, 100_000, 124)]
    [InlineData(99_999, 100_000, 999)]
    [InlineData(100_000, 100_000, 1000)]
    [InlineData(130_000, 100_000, 1000)]
    public void ProgressIsCompleteOnlyWhenTargetIsReached(
        int savedCents, int targetCents, int expectedTenths)
    {
        Assert.Equal(expectedTenths / 10m,
            SavingsCalculator.ProgressPercent(savedCents, targetCents));
    }

    private static SavingsGoal Goal(
        string name,
        long target,
        long rate,
        int priority = 1,
        long initial = 0,
        DateOnly? deadline = null,
        SavingsFrequency frequency = SavingsFrequency.Monthly)
        => new(name, target, initial, Today,
            deadline, rate, frequency, priority);

    [Fact]
    public void BudgetIsAllocatedByPriorityWithoutDoubleCounting()
    {
        var goals = new[]
        {
            Goal("Auto", 1200000, 20000, 3, 240000),
            Goal("Urlaub", 180000, 20000, 1, 45000),
            Goal("iPhone", 120000, 15000, 2, 30000),
            Goal("PS5", 55000, 5000, 4, 10000)
        };

        var result = SavingsCalculator.Calculate(
            goals, 30000, Today);

        Assert.Equal(60000m, result.RequestedNextMonthCents);
        Assert.Equal(30000L, result.AllocatedNextMonthCents);

        Assert.Equal(
            new long?[] { 20000, 10000, 0, 0 },
            result.Goals.Select(g => g.NextMonthAllocationCents));
    }

    [Fact]
    public void CompletedGoalsReleaseCapacityWithinSameMonth()
    {
        var first = Goal("First", 15000, 20000, 1);
        var second = Goal("Second", 30000, 20000, 2);

        var result = SavingsCalculator.Calculate(
            new[] { first, second }, 30000, Today);

        Assert.Equal(15000L, result.Goals[0].NextMonthAllocationCents);
        Assert.Equal(15000L, result.Goals[1].NextMonthAllocationCents);

        Assert.Equal(
            new DateOnly(2027, 1, 31),
            result.Goals[0].EstimatedCompletionDate);

        Assert.Equal(
            new DateOnly(2027, 2, 28),
            result.Goals[1].EstimatedCompletionDate);
    }

    [Fact]
    public void FutureCompletionAccountsForReleasedCapacity()
    {
        var first = Goal("First", 20000, 10000, 1);
        var second = Goal("Second", 20000, 10000, 2);

        var result = SavingsCalculator.Calculate(
            new[] { first, second }, 10000, Today);

        Assert.Equal(
            new DateOnly(2027, 2, 28),
            result.Goals[0].EstimatedCompletionDate);

        Assert.Equal(
            new DateOnly(2027, 4, 30),
            result.Goals[1].EstimatedCompletionDate);
    }

    [Fact]
    public void MissingCapacityDoesNotInventAllocations()
    {
        var result = SavingsCalculator.Calculate(
            new[] { Goal("Test", 100000, 20000) },
            null, Today);

        Assert.Null(result.CapacityCents);
        Assert.Null(result.AllocatedNextMonthCents);
        Assert.Null(result.Goals[0].NextMonthAllocationCents);
        Assert.Null(result.Goals[0].EstimatedCompletionDate);
    }

    [Fact]
    public void WeeklyRatesUseMonthlyPlanningEquivalent()
    {
        var goal = Goal(
            "Weekly", 100000, 2500,
            frequency: SavingsFrequency.Weekly);

        Assert.Equal(10833m, SavingsCalculator.MonthlyRate(goal));
    }

    [Fact]
    public void RequiredRateUsesAvailableMonthlyPeriods()
    {
        var goal = Goal(
            "Test", 100000, 20000,
            deadline: new DateOnly(2027, 3, 31));

        Assert.Equal(
            33334L,
            SavingsCalculator.RequiredMonthlyRate(goal, Today));
    }

    [Fact]
    public void DeadlineAssessmentUsesProjectedCompletionDate()
    {
        var goal = Goal(
            "Test", 100000, 50000,
            deadline: new DateOnly(2027, 2, 28));

        var sufficient = SavingsCalculator.Calculate(
            new[] { goal }, 50000, Today);

        var insufficient = SavingsCalculator.Calculate(
            new[] { goal }, 25000, Today);

        Assert.True(sufficient.Goals[0].MeetsDeadline == true);
        Assert.True(insufficient.Goals[0].MeetsDeadline == false);
    }

    [Fact]
    public void ZeroRateDoesNotGenerateFutureSavings()
    {
        var result = SavingsCalculator.Calculate(
            new[] { Goal("Test", 100000, 0) },
            30000, Today);

        Assert.Equal(0L, result.AllocatedNextMonthCents);
        Assert.Null(result.Goals[0].EstimatedCompletionDate);
    }

    [Fact]
    public void ProjectionDoesNotModifyActualSavings()
    {
        var goal = Goal("Test", 100000, 20000, initial: 30000);

        var result = SavingsCalculator.Calculate(
            new[] { goal }, 20000, Today);

        Assert.NotNull(result.Goals[0].EstimatedCompletionDate);
        Assert.Equal(30000L, goal.SavedCents);
        Assert.Empty(goal.Contributions);
        Assert.False(goal.IsCompleted);
    }

    [Fact]
    public void AlreadyCompletedGoalsDoNotConsumeCapacity()
    {
        var goal = Goal(
            "Completed", 100000, 20000, initial: 100000);

        var result = SavingsCalculator.Calculate(
            new[] { goal }, 20000, Today);

        Assert.Equal(0L, result.AllocatedNextMonthCents);
        Assert.Equal(Today, result.Goals[0].EstimatedCompletionDate);
    }

    [Fact]
    public void ExpiredDeadlineIsRecognized()
    {
        var goal = Goal("Test", 100000, 20000, deadline: Today);

        var result = SavingsCalculator.Calculate(
            new[] { goal }, 20000, Today);

        Assert.True(result.Goals[0].MeetsDeadline == false);
        Assert.Null(result.Goals[0].RequiredMonthlyCents);
    }

    [Fact]
    public void NegativeCapacityIsRejected()
    {
        Assert.Throws<ArgumentException>(() =>
            SavingsCalculator.Calculate(
                Array.Empty<SavingsGoal>(), -100, Today));
    }
}
