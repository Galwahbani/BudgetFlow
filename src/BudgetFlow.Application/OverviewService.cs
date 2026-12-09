using BudgetFlow.Domain;

namespace BudgetFlow.Application;

/// <summary>
/// Provides monthly and yearly financial summaries.
/// </summary>
public class OverviewService(ITransactionRepository transactions)
{
    public async Task<OverviewDto> GetMonthlyAsync(DateOnly month)
    {
        var end = InputValidation.EndOfMonth(month);

        var items = await transactions.ListAsync(
            new TransactionFilter(month, end));

        return BuildOverview(items);
    }

    public async Task<DashboardOverviewDto> GetMonthlyDashboardAsync(
        DateOnly month, DateOnly today)
    {
        var end = InputValidation.EndOfMonth(month);

        var items = await transactions.ListAsync(
            new TransactionFilter(month, end));

        var overview = BuildOverview(items);

        if (items.Count == 0)
        {
            return new DashboardOverviewDto(
                overview,
                Array.Empty<DailyBalanceDto>(),
                false,
                false);
        }

        var isCurrentMonth =
            month.Year == today.Year &&
            month.Month == today.Month;

        var latestRecordedDate = items.Max(t => t.Date);

        var includesFutureDates =
            items.Any(t => t.Date > today);

        var cutoff = end < today
            ? end
            : isCurrentMonth && today > latestRecordedDate
                ? today
                : latestRecordedDate;

        var dailyChanges = items
            .GroupBy(t => t.Date)
            .ToDictionary(
                group => group.Key,
                group => FinancialCalculator
                    .CalculateTotals(group));

        var dailyBalances = new List<DailyBalanceDto>();
        decimal cumulativeBalance = 0m;

        for (var day = 1; day <= cutoff.Day; day++)
        {
            var date = month.AddDays(day - 1);

            decimal dailyIncome = 0m;
            decimal dailyExpenses = 0m;

            if (dailyChanges.TryGetValue(date, out var change))
            {
                dailyIncome = change.Income;
                dailyExpenses = change.Expenses;
            }

            cumulativeBalance += dailyIncome - dailyExpenses;

            dailyBalances.Add(
                new DailyBalanceDto(
                    date,
                    cumulativeBalance,
                    dailyIncome,
                    dailyExpenses));
        }

        return new DashboardOverviewDto(
            overview,
            dailyBalances,
            isCurrentMonth && cutoff == today
                && !includesFutureDates,
            includesFutureDates);
    }

    public async Task<OverviewDto> GetYearlyAsync(int year)
    {
        if (year is < 1 or > 9999)
            throw new ArgumentException("Ungültiges Jahr.");

        var items = await transactions.ListAsync(
            new TransactionFilter(
                new DateOnly(year, 1, 1),
                new DateOnly(year, 12, 31)));

        return BuildOverview(items);
    }

    private static OverviewDto BuildOverview(
        IReadOnlyList<Transaction> items)
    {
        var totals = FinancialCalculator.CalculateTotals(items);

        var categoryExpenses = items
            .Where(t => t.Type == TransactionType.Expense)
            .GroupBy(t => t.Category.Name)
            .Select(g => new CategoryExpenseDto(
                g.Key,
                g.Sum(t => Money.ToEuros(t.AmountCents))))
            .OrderByDescending(c => c.Expenses)
            .ToList();

        var monthlyTotals = Enumerable.Range(1, 12)
            .Select(month =>
            {
                var result = FinancialCalculator.CalculateTotals(
                    items.Where(t => t.Date.Month == month));

                return new MonthlyTotalsDto(
                    month, result.Income, result.Expenses);
            })
            .ToList();

        return new OverviewDto(
            totals.Income,
            totals.Expenses,
            totals.Balance,
            categoryExpenses,
            monthlyTotals);
    }
}
