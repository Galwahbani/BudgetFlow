using BudgetFlow.Domain;
using Xunit;

namespace BudgetFlow.UnitTests;

public class BudgetTests
{
    [Fact]
    public void Constructor_OverallBudget_HasNoCategory()
    {
        var month = new DateOnly(2026, 12, 1);

        var budget = new Budget(month, 200000);

        Assert.Equal(month, budget.Month);
        Assert.Equal(200000L, budget.LimitCents);
        Assert.Null(budget.CategoryId);
        Assert.Null(budget.Category);
    }

    [Fact]
    public void Constructor_ExpenseCategory_CreatesCategoryBudget()
    {
        var category = new Category(
            "Lebensmittel", TransactionType.Expense);

        var budget = new Budget(
            new DateOnly(2026, 12, 1),
            50000,
            category);

        Assert.Equal(50000L, budget.LimitCents);
        Assert.Same(category, budget.Category);
    }

    [Fact]
    public void Constructor_IncomeCategory_IsRejected()
    {
        var category = new Category(
            "Gehalt", TransactionType.Income);

        Assert.Throws<ArgumentException>(() =>
            new Budget(
                new DateOnly(2026, 12, 1),
                50000,
                category));
    }

    [Fact]
    public void Constructor_MonthNotStartingOnFirstDay_IsRejected()
    {
        Assert.Throws<ArgumentException>(() =>
            new Budget(
                new DateOnly(2026, 12, 15),
                50000));
    }

    [Theory]
    [InlineData(0L)]
    [InlineData(-100L)]
    public void Constructor_InvalidLimit_IsRejected(long limit)
    {
        Assert.Throws<ArgumentException>(() =>
            new Budget(
                new DateOnly(2026, 12, 1),
                limit));
    }

    [Fact]
    public void UpdateLimit_ValidLimit_UpdatesBudget()
    {
        var budget = new Budget(
            new DateOnly(2026, 12, 1),
            50000);

        budget.UpdateLimit(75000);

        Assert.Equal(75000L, budget.LimitCents);
    }

    [Fact]
    public void UpdateLimit_InvalidLimit_PreservesOriginalLimit()
    {
        var budget = new Budget(
            new DateOnly(2026, 12, 1),
            50000);

        Assert.Throws<ArgumentException>(() =>
            budget.UpdateLimit(0));

        Assert.Equal(50000L, budget.LimitCents);
    }
}