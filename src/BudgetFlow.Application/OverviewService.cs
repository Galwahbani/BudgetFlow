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
        if (!ReportingPeriod.IsYear(year))
            throw new ArgumentException("Ungültiges Jahr.");

        var items = await transactions.ListAsync(
            new TransactionFilter(
                new DateOnly(year, 1, 1),
                new DateOnly(year, 12, 31)));

        return BuildOverview(items);
    }

    public async Task<ReportAnalyticsDto> GetReportAnalyticsAsync(
        int year, int month, DateOnly today)
    {
        if (!ReportingPeriod.IsYear(year) || month is < 0 or > 12)
            throw new ArgumentException("Ungültiger Zeitraum.");

        var yearly = month == 0;
        var start = new DateOnly(year, yearly ? 1 : month, 1);

        var end = yearly
            ? new DateOnly(year, 12, 31)
            : new DateOnly(
                year, month, DateTime.DaysInMonth(year, month));

        var availableHistory = (start.Year - 1) * 12
            + start.Month - 1;

        var lookback = yearly
            ? 0
            : Math.Min(5, availableHistory);

        var historyStart = start.AddMonths(-lookback);

        DateOnly? previousStart = yearly
            ? year > 1 ? start.AddYears(-1) : null
            : availableHistory > 0 ? start.AddMonths(-1) : null;

        var queryStart = previousStart is { } previous
            && previous < historyStart
                ? previous
                : historyStart;

        var items = await transactions.ListAsync(
            new TransactionFilter(queryStart, end));

        var selected = items
            .Where(t => t.Date >= start && t.Date <= end)
            .ToList();

        ReportTotalsDto Calculate(IEnumerable<Transaction> entries)
        {
            var totals = FinancialCalculator.CalculateTotals(entries);

            return new ReportTotalsDto(
                totals.Income,
                totals.Expenses,
                totals.Balance);
        }

        // Months without bookings are represented as missing data.
        var monthGroups = items
            .Where(t => t.Date >= historyStart)
            .GroupBy(t => new DateOnly(t.Date.Year, t.Date.Month, 1))
            .ToDictionary(g => g.Key, g => Calculate(g));

        var monthCount = yearly ? 12 : lookback + 1;

        var history = Enumerable.Range(0, monthCount)
            .Select(i =>
            {
                var date = historyStart.AddMonths(i);

                return new ReportMonthDto(
                    date,
                    monthGroups.TryGetValue(date, out var totals)
                        ? totals
                        : null);
            })
            .ToList();

        var currentMonth = new DateOnly(
            today.Year, today.Month, 1);

        // Only completed months with bookings contribute to averages.
        var completed = history
            .Where(p => p.Month < currentMonth && p.Totals is not null)
            .Select(p => p.Totals!)
            .ToList();

        ReportTotalsDto? average = completed.Count == 0
            ? null
            : new ReportTotalsDto(
                completed.Average(t => t.Income),
                completed.Average(t => t.Expenses),
                completed.Average(t => t.Balance));

        ReportComparisonDto? comparison = null;

        if (start <= today && previousStart is { } prior)
        {
            var currentEnd = end;
            DateOnly priorEnd;

            if (yearly)
            {
                priorEnd = new DateOnly(prior.Year, 12, 31);

                if (today <= end)
                {
                    var comparableDay = Math.Min(
                        today.Day,
                        DateTime.DaysInMonth(prior.Year, today.Month));

                    currentEnd = new DateOnly(
                        start.Year, today.Month, comparableDay);

                    priorEnd = new DateOnly(
                        prior.Year, today.Month, comparableDay);
                }
            }
            else
            {
                var priorDays = DateTime.DaysInMonth(
                    prior.Year, prior.Month);

                priorEnd = new DateOnly(
                    prior.Year, prior.Month, priorDays);

                if (today <= end)
                {
                    var comparableDays = Math.Min(today.Day, priorDays);

                    currentEnd = new DateOnly(
                        start.Year, start.Month, comparableDays);

                    priorEnd = new DateOnly(
                        prior.Year, prior.Month, comparableDays);
                }
            }

            var currentItems = selected
                .Where(t => t.Date <= currentEnd)
                .ToList();

            var previousItems = items
                .Where(t => t.Date >= prior && t.Date <= priorEnd)
                .ToList();

            if (currentItems.Count > 0 && previousItems.Count > 0)
            {
                comparison = new ReportComparisonDto(
                    Calculate(currentItems),
                    Calculate(previousItems),
                    start,
                    currentEnd,
                    prior,
                    priorEnd);
            }
        }

        return new ReportAnalyticsDto(
            BuildOverview(selected),
            history,
            comparison,
            completed.Count,
            average,
            selected.Any(t => t.Date > today));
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
