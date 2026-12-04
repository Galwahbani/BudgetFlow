namespace BudgetFlow.Domain;

/// <summary>
/// Calculates financial forecasts from historical transactions.
/// </summary>
public static class ForecastCalculator
{
    public static (
        DateOnly Start,
        DateOnly End
    ) GetHistoricalPeriod(DateOnly referenceDate)
    {
        var currentMonth = new DateOnly(
            referenceDate.Year,
            referenceDate.Month,
            1);

        return (
            currentMonth.AddMonths(-3),
            currentMonth.AddDays(-1)
        );
    }

    public static ForecastResult? Calculate(
        IEnumerable<Transaction> transactions,
        DateOnly referenceDate,
        int forecastMonths)
    {
        if (forecastMonths is not (3 or 6 or 12))
        {
            throw new ArgumentException(
                "Der Prognosezeitraum muss 3, 6 oder 12 Monate betragen.");
        }

        var (historyStart, historyEnd) =
            GetHistoricalPeriod(referenceDate);

        var historicalTransactions = transactions
            .Where(t => t.Date >= historyStart
                && t.Date <= historyEnd)
            .ToList();

        var monthlyTotals = new List<FinancialTotals>();

        for (var index = 0; index < 3; index++)
        {
            var monthStart = historyStart.AddMonths(index);
            var nextMonth = monthStart.AddMonths(1);

            var items = historicalTransactions
                .Where(t => t.Date >= monthStart
                    && t.Date < nextMonth)
                .ToList();

            if (items.Count == 0)
                return null;

            monthlyTotals.Add(
                FinancialCalculator.CalculateTotals(items));
        }

        var averageIncome = Math.Round(
            monthlyTotals.Average(m => m.Income),
            2,
            MidpointRounding.AwayFromZero);

        var averageExpenses = Math.Round(
            monthlyTotals.Average(m => m.Expenses),
            2,
            MidpointRounding.AwayFromZero);

        var monthlyBalance = averageIncome - averageExpenses;

        var forecastStart = new DateOnly(
            referenceDate.Year,
            referenceDate.Month,
            1).AddMonths(1);

        var months = new List<ForecastMonth>();

        for (var index = 0; index < forecastMonths; index++)
        {
            months.Add(new ForecastMonth(
                forecastStart.AddMonths(index),
                averageIncome,
                averageExpenses,
                monthlyBalance * (index + 1)));
        }

        return new ForecastResult(
            historyStart,
            historyEnd,
            averageIncome,
            averageExpenses,
            months);
    }
}

/// <summary>
/// Contains the projected financial values for one month.
/// </summary>
public sealed record ForecastMonth(
    DateOnly Month,
    decimal Income,
    decimal Expenses,
    decimal CumulativeBalance)
{
    public decimal Balance => Income - Expenses;
}

/// <summary>
/// Contains the historical averages and forecast results.
/// </summary>
public sealed record ForecastResult(
    DateOnly HistoryStart,
    DateOnly HistoryEnd,
    decimal AverageIncome,
    decimal AverageExpenses,
    IReadOnlyList<ForecastMonth> Months)
{
    public decimal MonthlyBalance =>
        AverageIncome - AverageExpenses;

    public decimal CumulativeBalance =>
        MonthlyBalance * Months.Count;
}