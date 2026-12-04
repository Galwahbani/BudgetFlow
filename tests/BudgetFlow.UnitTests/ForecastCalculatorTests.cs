using BudgetFlow.Domain;
using Xunit;

namespace BudgetFlow.UnitTests;

public class ForecastCalculatorTests
{
    private static readonly DateOnly ReferenceDate =
        new(2026, 12, 4);

    private static List<Transaction> CreateHistoricalTransactions()
    {
        var income = new Category(
            "Gehalt", TransactionType.Income);

        var expense = new Category(
            "Wohnen", TransactionType.Expense);

        return new List<Transaction>
        {
            new(400000, new DateOnly(2026, 9, 1), income),
            new(250000, new DateOnly(2026, 9, 15), expense),

            new(420000, new DateOnly(2026, 10, 1), income),
            new(290000, new DateOnly(2026, 10, 15), expense),

            new(410000, new DateOnly(2026, 11, 1), income),
            new(270000, new DateOnly(2026, 11, 15), expense)
        };
    }

    [Theory]
    [InlineData(3, 4200)]
    [InlineData(6, 8400)]
    [InlineData(12, 16800)]
    public void Calculate_ValidHistory_ReturnsCorrectForecast(
        int forecastMonths,
        int expectedTotal)
    {
        var result = ForecastCalculator.Calculate(
            CreateHistoricalTransactions(),
            ReferenceDate,
            forecastMonths);

        Assert.NotNull(result);

        Assert.Equal(4100m, result.AverageIncome);
        Assert.Equal(2700m, result.AverageExpenses);
        Assert.Equal(1400m, result.MonthlyBalance);

        Assert.Equal((decimal)expectedTotal,
            result.CumulativeBalance);

        Assert.Equal(forecastMonths, result.Months.Count);

        Assert.Equal(
            new DateOnly(2027, 1, 1),
            result.Months[0].Month);

        Assert.Equal(
            new DateOnly(2027, forecastMonths, 1),
            result.Months[^1].Month);

        Assert.Equal(1400m,
            result.Months[0].CumulativeBalance);

        Assert.Equal((decimal)expectedTotal,
            result.Months[^1].CumulativeBalance);
    }

    [Theory]
    [InlineData(150000L, -500)]
    [InlineData(100000L, 0)]
    public void Calculate_NegativeOrBalancedHistory_ReturnsCorrectBalance(
        long expenseCents,
        int expectedBalance)
    {
        var income = new Category(
            "Gehalt", TransactionType.Income);

        var expense = new Category(
            "Wohnen", TransactionType.Expense);

        var transactions = new List<Transaction>();

        for (var month = 9; month <= 11; month++)
        {
            var date = new DateOnly(2026, month, 1);

            transactions.Add(
                new Transaction(100000, date, income));

            transactions.Add(
                new Transaction(expenseCents, date, expense));
        }

        var result = ForecastCalculator.Calculate(
            transactions, ReferenceDate, 6);

        Assert.NotNull(result);

        Assert.Equal(
            (decimal)expectedBalance,
            result.MonthlyBalance);

        Assert.Equal(
            expectedBalance * 6m,
            result.CumulativeBalance);
    }

    [Fact]
    public void Calculate_MissingHistoricalMonth_ReturnsNull()
    {
        var transactions = CreateHistoricalTransactions()
            .Where(t => t.Date.Month != 10)
            .ToList();

        var result = ForecastCalculator.Calculate(
            transactions, ReferenceDate, 6);

        Assert.Null(result);
    }

    [Fact]
    public void Calculate_NoTransactions_ReturnsNull()
    {
        var result = ForecastCalculator.Calculate(
            Array.Empty<Transaction>(),
            ReferenceDate,
            6);

        Assert.Null(result);
    }

    [Fact]
    public void Calculate_OutsideHistoricalPeriod_IgnoresTransactions()
    {
        var transactions = CreateHistoricalTransactions();

        var income = new Category(
            "Gehalt", TransactionType.Income);

        transactions.Add(
            new Transaction(
                999999,
                new DateOnly(2026, 8, 31),
                income));

        transactions.Add(
            new Transaction(
                999999,
                new DateOnly(2026, 12, 1),
                income));

        transactions.Add(
            new Transaction(
                999999,
                new DateOnly(2027, 1, 1),
                income));

        var result = ForecastCalculator.Calculate(
            transactions, ReferenceDate, 6);

        Assert.NotNull(result);

        Assert.Equal(4100m, result.AverageIncome);
        Assert.Equal(2700m, result.AverageExpenses);

        Assert.Equal(
            new DateOnly(2026, 9, 1),
            result.HistoryStart);

        Assert.Equal(
            new DateOnly(2026, 11, 30),
            result.HistoryEnd);
    }

    [Fact]
    public void GetHistoricalPeriod_AcrossYearBoundary_ReturnsCorrectDates()
    {
        var referenceDate = new DateOnly(2027, 2, 15);

        var result =
            ForecastCalculator.GetHistoricalPeriod(referenceDate);

        Assert.Equal(
            new DateOnly(2026, 11, 1),
            result.Start);

        Assert.Equal(
            new DateOnly(2027, 1, 31),
            result.End);
    }

    [Fact]
    public void Calculate_FractionalAverages_RoundsToTwoDecimalPlaces()
    {
        var income = new Category(
            "Gehalt", TransactionType.Income);

        var expense = new Category(
            "Lebensmittel", TransactionType.Expense);

        var transactions = new[]
        {
            new Transaction(
                100, new DateOnly(2026, 9, 1), income),

            new Transaction(
                101, new DateOnly(2026, 10, 1), income),

            new Transaction(
                101, new DateOnly(2026, 11, 1), income),

            new Transaction(
                100, new DateOnly(2026, 9, 1), expense),

            new Transaction(
                100, new DateOnly(2026, 10, 1), expense),

            new Transaction(
                101, new DateOnly(2026, 11, 1), expense)
        };

        var result = ForecastCalculator.Calculate(
            transactions, ReferenceDate, 6);

        Assert.NotNull(result);

        Assert.Equal(1.01m, result.AverageIncome);
        Assert.Equal(1.00m, result.AverageExpenses);
        Assert.Equal(0.01m, result.MonthlyBalance);
        Assert.Equal(0.06m, result.CumulativeBalance);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    public void Calculate_InvalidForecastPeriod_ThrowsArgumentException(
        int forecastMonths)
    {
        Assert.Throws<ArgumentException>(() =>
            ForecastCalculator.Calculate(
                CreateHistoricalTransactions(),
                ReferenceDate,
                forecastMonths));
    }
}