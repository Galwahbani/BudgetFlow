using BudgetFlow.Domain;

namespace BudgetFlow.Application;

/// <summary>
/// Provides financial forecasts based on stored transactions.
/// </summary>
public class ForecastService(
    ITransactionRepository transactions)
{
    public async Task<ForecastDto?> GetAsync(
        DateOnly referenceDate,
        int forecastMonths)
    {
        if (forecastMonths is not (3 or 6 or 12))
        {
            throw new ArgumentException(
                "Der Prognosezeitraum muss 3, 6 oder 12 Monate betragen.");
        }

        var (historyStart, historyEnd) =
            ForecastCalculator.GetHistoricalPeriod(referenceDate);

        var items = await transactions.ListAsync(
            new TransactionFilter(
                historyStart,
                historyEnd));

        var forecast = ForecastCalculator.Calculate(
            items,
            referenceDate,
            forecastMonths);

        if (forecast is null)
            return null;

        var months = forecast.Months
            .Select(month => new ForecastMonthDto(
                month.Month,
                month.Income,
                month.Expenses,
                month.Balance,
                month.CumulativeBalance))
            .ToList();

        return new ForecastDto(
            forecast.HistoryStart,
            forecast.HistoryEnd,
            forecast.AverageIncome,
            forecast.AverageExpenses,
            forecast.MonthlyBalance,
            forecast.CumulativeBalance,
            months);
    }
}