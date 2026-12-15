using BudgetFlow.Application;
using BudgetFlow.Domain;
using Xunit;

namespace BudgetFlow.IntegrationTests;

public class BudgetPlanningWarningTests
{
    private static BudgetStatusDto Item(int id, int? category, decimal limit, decimal actual = 0m)
        => new(id, new DateOnly(2026, 12, 1), category, null, limit, actual, limit - actual, actual > limit);

    [Fact]
    public void BudgetExceedsIncomeAndCategoryTotalExceedsOverall()
    {
        var overall = Item(1, null, 3500m, 3000m);
        var result = BudgetPlanningWarnings.Calculate(250m,
            new[] { overall, Item(2, 4, 5000m) });
        Assert.Equal(3250m, result.IncomeGap);
        Assert.Equal(1500m, result.CategoryGap);
        Assert.Equal(500m, overall.Remaining);
        Assert.False(overall.IsExceeded);
    }

    [Fact]
    public void SumOfCategoryLimitsIsComparedNotOnlyIndividualLimits()
    {
        var result = BudgetPlanningWarnings.Calculate(5000m,
            new[] { Item(1, null, 3500m), Item(2, 4, 2000m), Item(3, 5, 2000m) });
        Assert.Equal(0m, result.IncomeGap);
        Assert.Equal(500m, result.CategoryGap);
    }

    [Fact]
    public void NoOverallBudgetMeansNoOverallComparison()
    {
        var result = BudgetPlanningWarnings.Calculate(0m, new[] { Item(1, 4, 5000m) });
        Assert.Equal(0m, result.IncomeGap);
        Assert.Equal(0m, result.CategoryGap);
    }

    [Fact]
    public void EqualityDoesNotWarn()
    {
        var result = BudgetPlanningWarnings.Calculate(500m,
            new[] { Item(1, null, 500m), Item(2, 4, 500m) });
        Assert.Equal(0m, result.IncomeGap);
        Assert.Equal(0m, result.CategoryGap);
    }

    [Fact]
    public void MultipleMaximumEntriesRemainExactInAggregates()
    {
        var category = new Category("Test", TransactionType.Income);
        var expense = new Category("Test", TransactionType.Expense);
        var day = new DateOnly(2026, 12, 1);
        var cents = Money.ToCents(Money.MaximumEntryAmount);
        var transactions = new[] { new Transaction(cents, day, category),
            new Transaction(cents, day, category), new Transaction(cents, day, expense),
            new Transaction(1L, day, expense) };
        var totals = FinancialCalculator.CalculateTotals(transactions);
        Assert.Equal(2000000m, totals.Income);
        Assert.Equal(1000000.01m, totals.Expenses);
        Assert.Equal(999999.99m, totals.Balance);
    }
}