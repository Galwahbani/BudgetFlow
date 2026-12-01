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
