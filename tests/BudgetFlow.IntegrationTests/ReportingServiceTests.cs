using BudgetFlow.Application;
using BudgetFlow.Domain;
using BudgetFlow.Infrastructure;
using Xunit;

namespace BudgetFlow.IntegrationTests;

public class ReportingServiceTests
{
    [Fact]
    public async Task OverviewService_ReturnsCorrectMonthlyAndYearlyTotals()
    {
        using var database = new TestDatabase();

        using (var context = database.CreateContext())
        {
            var income = context.Categories.Single(
                c => c.Name == "Gehalt");

            var expense = context.Categories.Single(
                c => c.Name == "Wohnen");

            context.Transactions.AddRange(
                new Transaction(
                    300000,
                    new DateOnly(2026, 12, 1),
                    income),

                new Transaction(
                    120000,
                    new DateOnly(2026, 12, 31),
                    expense),

                new Transaction(
                    200000,
                    new DateOnly(2026, 11, 1),
                    income),

                new Transaction(
                    80000,
                    new DateOnly(2026, 11, 15),
                    expense),

                new Transaction(
                    999999,
                    new DateOnly(2027, 1, 1),
                    income));

            await context.SaveChangesAsync();
        }

        using var verification = database.CreateContext();

        var repository =
            new TransactionRepository(verification);

        var service = new OverviewService(repository);

        var monthly = await service.GetMonthlyAsync(
            new DateOnly(2026, 12, 1));

        Assert.Equal(3000m, monthly.Income);
        Assert.Equal(1200m, monthly.Expenses);
        Assert.Equal(1800m, monthly.Balance);

        var category = Assert.Single(
            monthly.CategoryExpenses);

        Assert.Equal("Wohnen", category.CategoryName);
        Assert.Equal(1200m, category.Expenses);

        var yearly = await service.GetYearlyAsync(2026);

        Assert.Equal(5000m, yearly.Income);
        Assert.Equal(2000m, yearly.Expenses);
        Assert.Equal(3000m, yearly.Balance);
        Assert.Equal(12, yearly.MonthlyTotals.Count);

        var december = yearly.MonthlyTotals.Single(
            m => m.Month == 12);

        Assert.Equal(3000m, december.Income);
        Assert.Equal(1200m, december.Expenses);
    }

    [Fact]
    public async Task ForecastService_StoredHistory_ReturnsCorrectForecast()
    {
        using var database = new TestDatabase();

        using (var context = database.CreateContext())
        {
            var income = context.Categories.Single(
                c => c.Name == "Gehalt");

            var expense = context.Categories.Single(
                c => c.Name == "Wohnen");

            context.Transactions.AddRange(
                new Transaction(
                    400000,
                    new DateOnly(2026, 9, 1),
                    income),

                new Transaction(
                    250000,
                    new DateOnly(2026, 9, 15),
                    expense),

                new Transaction(
                    420000,
                    new DateOnly(2026, 10, 1),
                    income),

                new Transaction(
                    290000,
                    new DateOnly(2026, 10, 15),
                    expense),

                new Transaction(
                    410000,
                    new DateOnly(2026, 11, 1),
                    income),

                new Transaction(
                    270000,
                    new DateOnly(2026, 11, 15),
                    expense),

                new Transaction(
                    999999,
                    new DateOnly(2026, 12, 1),
                    income));

            await context.SaveChangesAsync();
        }

        using var verification = database.CreateContext();

        var repository =
            new TransactionRepository(verification);

        var service = new ForecastService(repository);

        var result = await service.GetAsync(
            new DateOnly(2026, 12, 4), 6);

        Assert.NotNull(result);

        Assert.Equal(4100m, result.AverageIncome);
        Assert.Equal(2700m, result.AverageExpenses);
        Assert.Equal(1400m, result.MonthlyBalance);
        Assert.Equal(8400m, result.CumulativeBalance);

        Assert.Equal(6, result.Months.Count);

        Assert.Equal(
            new DateOnly(2027, 1, 1),
            result.Months[0].Month);

        Assert.Equal(
            new DateOnly(2027, 6, 1),
            result.Months[^1].Month);

        Assert.Equal(8400m,
            result.Months[^1].CumulativeBalance);

        using var finalVerification =
            database.CreateContext();

        Assert.Equal(
            7, finalVerification.Transactions.Count());

        Assert.Empty(finalVerification.Budgets);
    }

    [Fact]
    public async Task ForecastService_EmptyDatabase_ReturnsNull()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        var repository =
            new TransactionRepository(context);

        var service = new ForecastService(repository);

        var result = await service.GetAsync(
            new DateOnly(2026, 12, 4), 6);

        Assert.Null(result);
    }
}