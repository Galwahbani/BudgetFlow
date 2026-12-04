using BudgetFlow.Domain;
using Xunit;

namespace BudgetFlow.UnitTests;

public class FinancialCalculatorTests
{
    private static readonly DateOnly Month =
        new(2026, 12, 1);

    [Fact]
    public void CalculateTotals_MixedTransactions_ReturnsCorrectTotals()
    {
        var income = new Category(
            "Gehalt", TransactionType.Income);

        var expense = new Category(
            "Wohnen", TransactionType.Expense);

        var transactions = new[]
        {
            new Transaction(250000, Month, income),
            new Transaction(50000, Month, income),
            new Transaction(100000, Month, expense),
            new Transaction(25000, Month, expense)
        };

        var result =
            FinancialCalculator.CalculateTotals(transactions);

        Assert.Equal(3000m, result.Income);
        Assert.Equal(1250m, result.Expenses);
        Assert.Equal(1750m, result.Balance);
    }

    [Fact]
    public void CalculateTotals_NoTransactions_ReturnsZero()
    {
        var result = FinancialCalculator.CalculateTotals(
            Array.Empty<Transaction>());

        Assert.Equal(0m, result.Income);
        Assert.Equal(0m, result.Expenses);
        Assert.Equal(0m, result.Balance);
    }

    [Fact]
    public void CalculateTotals_ExpensesExceedIncome_ReturnsDeficit()
    {
        var income = new Category(
            "Gehalt", TransactionType.Income);

        var expense = new Category(
            "Wohnen", TransactionType.Expense);

        var transactions = new[]
        {
            new Transaction(100000, Month, income),
            new Transaction(150000, Month, expense)
        };

        var result =
            FinancialCalculator.CalculateTotals(transactions);

        Assert.Equal(-500m, result.Balance);
    }

    [Fact]
    public void CalculateBudgetStatus_OverallBudget_UsesOnlyMonthlyExpenses()
    {
        var income = new Category(
            "Gehalt", TransactionType.Income);

        var housing = new Category(
            "Wohnen", TransactionType.Expense);

        var food = new Category(
            "Lebensmittel", TransactionType.Expense);

        var budget = new Budget(Month, 150000);

        var transactions = new[]
        {
            new Transaction(80000, Month, housing),
            new Transaction(30000, Month, food),

            new Transaction(
                20000, new DateOnly(2026, 12, 31), food),

            new Transaction(250000, Month, income),

            new Transaction(
                50000, new DateOnly(2026, 11, 30), housing),

            new Transaction(
                40000, new DateOnly(2027, 1, 1), housing),

            new Transaction(
                60000, new DateOnly(2025, 12, 1), housing)
        };

        var result = FinancialCalculator.CalculateBudgetStatus(
            budget, transactions);

        Assert.Equal(1500m, result.Limit);
        Assert.Equal(1300m, result.ActualExpenses);
        Assert.Equal(200m, result.Remaining);
        Assert.False(result.IsExceeded);
    }

    [Fact]
    public void CalculateBudgetStatus_CategoryBudget_UsesOnlyMatchingCategory()
    {
        var food = new Category(
            "Lebensmittel", TransactionType.Expense);

        var housing = new Category(
            "Wohnen", TransactionType.Expense);

        var budget = new Budget(Month, 50000, food);

        var transactions = new[]
        {
            new Transaction(20000, Month, food),
            new Transaction(10000, Month, food),
            new Transaction(80000, Month, housing),

            new Transaction(
                10000, new DateOnly(2026, 11, 1), food)
        };

        var result = FinancialCalculator.CalculateBudgetStatus(
            budget, transactions);

        Assert.Equal(300m, result.ActualExpenses);
        Assert.Equal(200m, result.Remaining);
        Assert.False(result.IsExceeded);
    }

    [Theory]
    [InlineData(40000L, 10000L, false)]
    [InlineData(50000L, 0L, false)]
    [InlineData(60000L, -10000L, true)]
    public void CalculateBudgetStatus_DifferentExpenseLevels_ReturnsCorrectStatus(
        long expenseCents,
        long expectedRemainingCents,
        bool expectedExceeded)
    {
        var category = new Category(
            "Lebensmittel", TransactionType.Expense);

        var budget = new Budget(Month, 50000);

        var transactions = new[]
        {
            new Transaction(expenseCents, Month, category)
        };

        var result = FinancialCalculator.CalculateBudgetStatus(
            budget, transactions);

        Assert.Equal(
            expectedRemainingCents / 100m,
            result.Remaining);

        Assert.Equal(expectedExceeded, result.IsExceeded);
    }
}