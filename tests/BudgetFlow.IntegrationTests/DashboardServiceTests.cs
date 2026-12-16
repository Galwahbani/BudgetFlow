using BudgetFlow.Application;
using BudgetFlow.Domain;
using BudgetFlow.Infrastructure;
using Xunit;

namespace BudgetFlow.IntegrationTests;

public class DashboardServiceTests
{
    private static async Task SeedAsync(
        TestDatabase database,
        params (DateOnly Date, long Cents, bool IsIncome)[] entries)
    {
        using var context = database.CreateContext();

        var income = context.Categories.Single(
            c => c.Name == "Gehalt");

        var expense = context.Categories.Single(
            c => c.Name == "Wohnen");

        foreach (var entry in entries)
        {
            context.Transactions.Add(
                new Transaction(
                    entry.Cents,
                    entry.Date,
                    entry.IsIncome ? income : expense));
        }

        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task CurrentMonth_ReturnsDailyCumulativeBalances()
    {
        using var database = new TestDatabase();

        await SeedAsync(database,
            (new DateOnly(2026, 12, 1), 10000, false),
            (new DateOnly(2026, 12, 3), 20000, true),
            (new DateOnly(2026, 12, 3), 2500, false),
            (new DateOnly(2026, 11, 30), 999999, true),
            (new DateOnly(2027, 1, 1), 999999, true));

        using var context = database.CreateContext();

        var service = new OverviewService(
            new TransactionRepository(context));

        var result = await service.GetMonthlyDashboardAsync(
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 5));

        Assert.Equal(200m, result.Overview.Income);
        Assert.Equal(125m, result.Overview.Expenses);
        Assert.Equal(75m, result.Overview.Balance);

        Assert.Equal(
            new decimal[] { -100m, -100m, 75m, 75m, 75m },
            result.DailyBalances.Select(d => d.Balance).ToArray());

        Assert.Equal(
            new DateOnly(2026, 12, 1),
            result.DailyBalances[0].Date);

        Assert.Equal(
            new DateOnly(2026, 12, 5),
            result.DailyBalances[^1].Date);

        Assert.Equal(0m, result.DailyBalances[0].Income);
        Assert.Equal(100m, result.DailyBalances[0].Expenses);

        Assert.Equal(0m, result.DailyBalances[1].Income);
        Assert.Equal(0m, result.DailyBalances[1].Expenses);

        Assert.Equal(200m, result.DailyBalances[2].Income);
        Assert.Equal(25m, result.DailyBalances[2].Expenses);

        Assert.Equal(
            result.Overview.Income,
            result.DailyBalances.Sum(d => d.Income));

        Assert.Equal(
            result.Overview.Expenses,
            result.DailyBalances.Sum(d => d.Expenses));

        Assert.True(result.PulseEndpoint);
        Assert.False(result.IncludesFutureDates);
    }

    [Fact]
    public async Task HistoricalMonth_ExtendsToLeapYearMonthEnd()
    {
        using var database = new TestDatabase();

        await SeedAsync(database,
            (new DateOnly(2024, 2, 1), 100000, true),
            (new DateOnly(2024, 2, 28), 25000, false));

        using var context = database.CreateContext();

        var service = new OverviewService(
            new TransactionRepository(context));

        var result = await service.GetMonthlyDashboardAsync(
            new DateOnly(2024, 2, 1),
            new DateOnly(2024, 3, 5));

        Assert.Equal(29, result.DailyBalances.Count);

        Assert.Equal(
            new DateOnly(2024, 2, 29),
            result.DailyBalances[^1].Date);

        Assert.Equal(750m, result.DailyBalances[^1].Balance);
        Assert.Equal(750m, result.Overview.Balance);
        Assert.False(result.PulseEndpoint);
        Assert.False(result.IncludesFutureDates);
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(9999, 12)]
    public async Task CalendarBoundaries_IncludeLastDayOfMonth(int year, int month)
    {
        Assert.True(ReportingPeriod.TryGetMonth(year, month, out var start));
        var lastDay = new DateOnly(year, month, DateTime.DaysInMonth(year, month));
        using var database = new TestDatabase();
        await SeedAsync(database, (lastDay, 123, true));
        using var context = database.CreateContext();
        var service = new OverviewService(new TransactionRepository(context));

        var dashboard = await service.GetMonthlyDashboardAsync(start, DateOnly.MaxValue);
        var report = await service.GetReportAnalyticsAsync(year, month, DateOnly.MaxValue);

        Assert.Equal(lastDay, dashboard.DailyBalances.Last().Date);
        Assert.Equal(1.23m, dashboard.Overview.Balance);
        Assert.Equal(1.23m, report.Overview.Balance);
    }

    [Fact]
    public async Task CurrentMonth_WithFutureEntries_DisablesPulse()
    {
        using var database = new TestDatabase();

        await SeedAsync(database,
            (new DateOnly(2026, 12, 1), 100000, true),
            (new DateOnly(2026, 12, 15), 30000, false));

        using var context = database.CreateContext();

        var service = new OverviewService(
            new TransactionRepository(context));

        var result = await service.GetMonthlyDashboardAsync(
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 9));

        Assert.Equal(15, result.DailyBalances.Count);
        Assert.Equal(1000m, result.DailyBalances[8].Balance);
        Assert.Equal(700m, result.DailyBalances[^1].Balance);
        Assert.Equal(700m, result.Overview.Balance);

        Assert.Equal(
            new DateOnly(2026, 12, 15),
            result.DailyBalances[^1].Date);

        Assert.True(result.IncludesFutureDates);
        Assert.False(result.PulseEndpoint);
    }

    [Fact]
    public async Task FutureMonth_ReturnsRecordedEntriesWithoutPulse()
    {
        using var database = new TestDatabase();

        await SeedAsync(database,
            (new DateOnly(2027, 1, 3), 25000, false));

        using var context = database.CreateContext();

        var service = new OverviewService(
            new TransactionRepository(context));

        var result = await service.GetMonthlyDashboardAsync(
            new DateOnly(2027, 1, 1),
            new DateOnly(2026, 12, 9));

        Assert.Equal(
            new decimal[] { 0m, 0m, -250m },
            result.DailyBalances.Select(d => d.Balance).ToArray());

        Assert.Equal(-250m, result.Overview.Balance);
        Assert.True(result.IncludesFutureDates);
        Assert.False(result.PulseEndpoint);
    }

    [Fact]
    public async Task EmptyMonth_ReturnsNoChartData()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        var service = new OverviewService(
            new TransactionRepository(context));

        var result = await service.GetMonthlyDashboardAsync(
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 9));

        Assert.Empty(result.DailyBalances);
        Assert.Equal(0m, result.Overview.Income);
        Assert.Equal(0m, result.Overview.Expenses);
        Assert.Equal(0m, result.Overview.Balance);
        Assert.False(result.PulseEndpoint);
        Assert.False(result.IncludesFutureDates);
    }

    [Fact]
    public async Task ZeroBalance_WithTransactions_RetainsChartData()
    {
        using var database = new TestDatabase();

        await SeedAsync(database,
            (new DateOnly(2026, 12, 1), 50000, true),
            (new DateOnly(2026, 12, 1), 50000, false));

        using var context = database.CreateContext();

        var service = new OverviewService(
            new TransactionRepository(context));

        var result = await service.GetMonthlyDashboardAsync(
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 3));

        Assert.Equal(500m, result.Overview.Income);
        Assert.Equal(500m, result.Overview.Expenses);
        Assert.Equal(0m, result.Overview.Balance);

        Assert.Equal(3, result.DailyBalances.Count);

        Assert.All(result.DailyBalances,
            day => Assert.Equal(0m, day.Balance));

        Assert.True(result.PulseEndpoint);
        Assert.False(result.IncludesFutureDates);
    }
}
