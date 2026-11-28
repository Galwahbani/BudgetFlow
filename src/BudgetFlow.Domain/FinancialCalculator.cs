namespace BudgetFlow.Domain;

/// <summary>
/// Contains financial calculations independent of storage and presentation.
/// </summary>
public static class FinancialCalculator
{
    public static FinancialTotals CalculateTotals(
        IEnumerable<Transaction> transactions)
    {
        decimal income = 0m;
        decimal expenses = 0m;

        foreach (var transaction in transactions)
        {
            decimal amount = Money.ToEuros(transaction.AmountCents);

            if (transaction.Type == TransactionType.Income)
                income += amount;
            else
                expenses += amount;
        }

        return new FinancialTotals(income, expenses);
    }

    public static BudgetStatus CalculateBudgetStatus(
        Budget budget, IEnumerable<Transaction> transactions)
    {
        decimal expenses = transactions
            .Where(t => t.Type == TransactionType.Expense)
            .Where(t => t.Date.Year == budget.Month.Year
                && t.Date.Month == budget.Month.Month)
            .Where(t => budget.CategoryId is null
                || ReferenceEquals(t.Category, budget.Category)
                || (budget.CategoryId > 0
                    && t.CategoryId == budget.CategoryId))
            .Sum(t => Money.ToEuros(t.AmountCents));

        return new BudgetStatus(
            Money.ToEuros(budget.LimitCents), expenses);
    }
}

/// <summary>
/// Contains the calculated financial totals.
/// </summary>
public sealed record FinancialTotals(decimal Income, decimal Expenses)
{
    public decimal Balance => Income - Expenses;
}

/// <summary>
/// Contains the calculated status of a monthly budget.
/// </summary>
public sealed record BudgetStatus(decimal Limit, decimal ActualExpenses)
{
    public decimal Remaining => Limit - ActualExpenses;
    public bool IsExceeded => Remaining < 0;
}
