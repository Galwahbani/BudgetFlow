using BudgetFlow.Application;
using BudgetFlow.Domain;
using BudgetFlow.Infrastructure;
using Xunit;

namespace BudgetFlow.IntegrationTests;

public class ReportAnalyticsTests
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

    private static async Task<ReportAnalyticsDto> AnalyzeAsync(
        TestDatabase database,
        int year,
        int month,
        DateOnly today)
    {
        using var context = database.CreateContext();

        var service = new OverviewService(
            new TransactionRepository(context));

        return await service.GetReportAnalyticsAsync(
            year, month, today);
    }

    [Fact]
    public async Task CurrentMonth_ComparesEquivalentElapsedPeriods()
    {
        using var database = new TestDatabase();

        await SeedAsync(database,
            (new DateOnly(2026, 11, 1), 300000, true),
            (new DateOnly(2026, 11, 5), 50000, false),
            (new DateOnly(2026, 11, 20), 90000, false),
            (new DateOnly(2026, 12, 1), 350000, true),
            (new DateOnly(2026, 12, 5), 70000, false));

        var result = await AnalyzeAsync(
            database, 2026, 12,
            new DateOnly(2026, 12, 10));

        var comparison = Assert.IsType<ReportComparisonDto>(
            result.Comparison);

        Assert.Equal(3500m, result.Overview.Income);
        Assert.Equal(700m, result.Overview.Expenses);
        Assert.Equal(2800m, result.Overview.Balance);

        Assert.Equal(3500m, comparison.Current.Income);
        Assert.Equal(700m, comparison.Current.Expenses);

        Assert.Equal(3000m, comparison.Previous.Income);
        Assert.Equal(500m, comparison.Previous.Expenses);
        Assert.Equal(2500m, comparison.Previous.Balance);

        Assert.Equal(
            new DateOnly(2026, 12, 10),
            comparison.CurrentEnd);

        Assert.Equal(
            new DateOnly(2026, 11, 10),
            comparison.PreviousEnd);
    }

    [Fact]
    public async Task CompletedMonth_ComparesFullMonths()
    {
        using var database = new TestDatabase();

        await SeedAsync(database,
            (new DateOnly(2026, 10, 1), 200000, true),
            (new DateOnly(2026, 10, 31), 50000, false),
            (new DateOnly(2026, 11, 1), 300000, true),
            (new DateOnly(2026, 11, 30), 80000, false));

        var result = await AnalyzeAsync(
            database, 2026, 11,
            new DateOnly(2026, 12, 10));

        var comparison = Assert.IsType<ReportComparisonDto>(
            result.Comparison);

        Assert.Equal(2200m, comparison.Current.Balance);
        Assert.Equal(1500m, comparison.Previous.Balance);

        Assert.Equal(
            new DateOnly(2026, 11, 30),
            comparison.CurrentEnd);

        Assert.Equal(
            new DateOnly(2026, 10, 31),
            comparison.PreviousEnd);
    }

    [Fact]
    public async Task CurrentYear_ComparesEquivalentYearToDatePeriods()
    {
        using var database = new TestDatabase();

        await SeedAsync(database,
            (new DateOnly(2025, 1, 1), 100000, true),
            (new DateOnly(2025, 6, 5), 20000, false),
            (new DateOnly(2025, 6, 20), 30000, false),
            (new DateOnly(2025, 12, 1), 999999, true),
            (new DateOnly(2026, 1, 1), 200000, true),
            (new DateOnly(2026, 6, 5), 40000, false),
            (new DateOnly(2026, 7, 1), 50000, false));

        var result = await AnalyzeAsync(
            database, 2026, 0,
            new DateOnly(2026, 6, 10));

        var comparison = Assert.IsType<ReportComparisonDto>(
            result.Comparison);

        Assert.Equal(12, result.Months.Count);

        Assert.Equal(2000m, comparison.Current.Income);
        Assert.Equal(400m, comparison.Current.Expenses);

        Assert.Equal(1000m, comparison.Previous.Income);
        Assert.Equal(200m, comparison.Previous.Expenses);

        Assert.Equal(
            new DateOnly(2026, 6, 10),
            comparison.CurrentEnd);

        Assert.Equal(
            new DateOnly(2025, 6, 10),
            comparison.PreviousEnd);

        Assert.Equal(900m, result.Overview.Expenses);
        Assert.True(result.IncludesFutureDates);
    }

    [Fact]
    public async Task CompletedYear_ComparesFullCalendarYears()
    {
        using var database = new TestDatabase();

        await SeedAsync(database,
            (new DateOnly(2024, 1, 1), 200000, true),
            (new DateOnly(2024, 12, 31), 50000, false),
            (new DateOnly(2025, 1, 1), 300000, true),
            (new DateOnly(2025, 12, 31), 80000, false),
            (new DateOnly(2026, 1, 1), 999999, true));

        var result = await AnalyzeAsync(
            database, 2025, 0,
            new DateOnly(2026, 12, 10));

        var comparison = Assert.IsType<ReportComparisonDto>(
            result.Comparison);

        Assert.Equal(2200m, comparison.Current.Balance);
        Assert.Equal(1500m, comparison.Previous.Balance);

        Assert.Equal(3000m, result.Overview.Income);

        Assert.Equal(
            new DateOnly(2025, 12, 31),
            comparison.CurrentEnd);

        Assert.Equal(
            new DateOnly(2024, 12, 31),
            comparison.PreviousEnd);
    }

    [Fact]
    public async Task Averages_ExcludeEmptyAndIncompleteMonths()
    {
        using var database = new TestDatabase();

        await SeedAsync(database,
            (new DateOnly(2026, 9, 1), 300000, true),
            (new DateOnly(2026, 9, 5), 100000, false),
            (new DateOnly(2026, 11, 1), 400000, true),
            (new DateOnly(2026, 11, 5), 200000, false),
            (new DateOnly(2026, 12, 1), 900000, true));

        var result = await AnalyzeAsync(
            database, 2026, 12,
            new DateOnly(2026, 12, 10));

        Assert.Equal(6, result.Months.Count);
        Assert.Equal(2, result.AverageMonthCount);

        var average = Assert.IsType<ReportTotalsDto>(
            result.Average);

        Assert.Equal(3500m, average.Income);
        Assert.Equal(1500m, average.Expenses);
        Assert.Equal(2000m, average.Balance);

        var october = result.Months.Single(
            p => p.Month == new DateOnly(2026, 10, 1));

        Assert.Null(october.Totals);

        Assert.Equal(9000m,
            result.Months.Last().Totals!.Income);
    }

    [Fact]
    public async Task EmptyDatabase_ReturnsNoComparisonOrAverage()
    {
        using var database = new TestDatabase();

        var result = await AnalyzeAsync(
            database, 2026, 12,
            new DateOnly(2026, 12, 10));

        Assert.Equal(0m, result.Overview.Income);
        Assert.Equal(0m, result.Overview.Expenses);
        Assert.Equal(0m, result.Overview.Balance);

        Assert.Equal(6, result.Months.Count);
        Assert.All(result.Months, m => Assert.Null(m.Totals));

        Assert.Equal(0, result.AverageMonthCount);
        Assert.Null(result.Average);
        Assert.Null(result.Comparison);
        Assert.False(result.IncludesFutureDates);
    }

    [Fact]
    public async Task ZeroBalance_WithBookings_IsNotMissingData()
    {
        using var database = new TestDatabase();

        await SeedAsync(database,
            (new DateOnly(2026, 11, 1), 50000, true),
            (new DateOnly(2026, 11, 1), 50000, false),
            (new DateOnly(2026, 12, 1), 100000, true),
            (new DateOnly(2026, 12, 1), 100000, false));

        var result = await AnalyzeAsync(
            database, 2026, 12,
            new DateOnly(2026, 12, 10));

        Assert.Equal(0m, result.Overview.Balance);
        Assert.Equal(1, result.AverageMonthCount);

        Assert.NotNull(result.Months.Last().Totals);
        Assert.Equal(0m, result.Months.Last().Totals!.Balance);

        Assert.NotNull(result.Average);
        Assert.Equal(0m, result.Average!.Balance);

        Assert.NotNull(result.Comparison);
        Assert.Equal(0m, result.Comparison!.Previous.Balance);
    }

    [Fact]
    public async Task FutureBookings_AreExcludedFromCurrentComparison()
    {
        using var database = new TestDatabase();

        await SeedAsync(database,
            (new DateOnly(2026, 11, 1), 100000, true),
            (new DateOnly(2026, 12, 1), 200000, true),
            (new DateOnly(2026, 12, 20), 50000, false),
            (new DateOnly(2027, 1, 5), 25000, false));

        var result = await AnalyzeAsync(
            database, 2026, 12,
            new DateOnly(2026, 12, 10));

        Assert.True(result.IncludesFutureDates);

        Assert.Equal(1500m, result.Overview.Balance);

        var comparison = Assert.IsType<ReportComparisonDto>(
            result.Comparison);

        Assert.Equal(2000m, comparison.Current.Balance);
        Assert.Equal(0m, comparison.Current.Expenses);

        var future = await AnalyzeAsync(
            database, 2027, 1,
            new DateOnly(2026, 12, 10));

        Assert.True(future.IncludesFutureDates);
        Assert.Null(future.Comparison);
        Assert.Equal(-250m, future.Overview.Balance);
    }

    [Fact]
    public async Task JanuaryComparison_UsesDecemberOfPreviousYear()
    {
        using var database = new TestDatabase();

        await SeedAsync(database,
            (new DateOnly(2026, 12, 1), 100000, true),
            (new DateOnly(2027, 1, 1), 200000, true));

        var result = await AnalyzeAsync(
            database, 2027, 1,
            new DateOnly(2027, 1, 10));

        var comparison = Assert.IsType<ReportComparisonDto>(
            result.Comparison);

        Assert.Equal(
            new DateOnly(2026, 12, 1),
            comparison.PreviousStart);

        Assert.Equal(
            new DateOnly(2026, 12, 10),
            comparison.PreviousEnd);

        Assert.Equal(1000m, comparison.Previous.Income);
        Assert.Equal(2000m, comparison.Current.Income);

        Assert.Equal(
            new DateOnly(2026, 8, 1),
            result.Months.First().Month);

        Assert.Equal(
            new DateOnly(2027, 1, 1),
            result.Months.Last().Month);
    }

    [Fact]
    public async Task LeapDay_UsesComparableCalendarDates()
    {
        using var database = new TestDatabase();

        await SeedAsync(database,
            (new DateOnly(2023, 2, 1), 100000, true),
            (new DateOnly(2024, 2, 1), 200000, true),
            (new DateOnly(2024, 2, 29), 50000, false),
            (new DateOnly(2024, 3, 1), 300000, true),
            (new DateOnly(2024, 3, 30), 70000, false));

        var yearly = await AnalyzeAsync(
            database, 2024, 0,
            new DateOnly(2024, 2, 29));

        var yearComparison =
            Assert.IsType<ReportComparisonDto>(
                yearly.Comparison);

        Assert.Equal(
            new DateOnly(2024, 2, 28),
            yearComparison.CurrentEnd);

        Assert.Equal(
            new DateOnly(2023, 2, 28),
            yearComparison.PreviousEnd);

        Assert.Equal(0m, yearComparison.Current.Expenses);
        Assert.Equal(1200m, yearly.Overview.Expenses);

        var monthly = await AnalyzeAsync(
            database, 2024, 3,
            new DateOnly(2024, 3, 30));

        var monthComparison =
            Assert.IsType<ReportComparisonDto>(
                monthly.Comparison);

        Assert.Equal(
            new DateOnly(2024, 3, 29),
            monthComparison.CurrentEnd);

        Assert.Equal(
            new DateOnly(2024, 2, 29),
            monthComparison.PreviousEnd);

        Assert.Equal(3000m, monthComparison.Current.Balance);
        Assert.Equal(1500m, monthComparison.Previous.Balance);

        Assert.Equal(2300m, monthly.Overview.Balance);
    }
}
