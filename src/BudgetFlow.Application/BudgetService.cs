using BudgetFlow.Domain;

namespace BudgetFlow.Application;

/// <summary>
/// Coordinates monthly budgets and their financial evaluation.
/// </summary>
public class BudgetService(
    IBudgetRepository budgets,
    ITransactionRepository transactions,
    ICategoryRepository categories)
{
    public async Task CreateAsync(BudgetInput input)
    {
        InputValidation.ValidateMonth(input.Month);

        Money.ValidateEntryAmount(input.Limit);
        var limit = InputValidation.ToCents(input.Limit);

        Category? category = null;

        if (input.CategoryId.HasValue)
        {
            category = await categories.GetAsync(
                input.CategoryId.Value);

            if (category is null ||
                category.Type != TransactionType.Expense)
                throw new ArgumentException(
                    "Bitte wählen Sie eine Ausgabenkategorie.");
        }

        if (await budgets.ExistsAsync(
            input.Month, input.CategoryId))
            throw new InvalidOperationException(
                "Für diesen Monat existiert bereits ein solches Budget.");

        var budget = new Budget(input.Month, limit, category);

        await budgets.AddAsync(budget);
    }

    public async Task UpdateLimitAsync(int id, decimal limit)
    {
        var budget = await FindAsync(id);

        Money.ValidateEntryAmount(limit);
        budget.UpdateLimit(InputValidation.ToCents(limit));

        await budgets.UpdateAsync(budget);
    }

    public async Task DeleteAsync(int id)
    {
        var budget = await FindAsync(id);

        await budgets.DeleteAsync(budget);
    }

    public async Task<IReadOnlyList<BudgetDto>> ListAsync(DateOnly month)
    {
        InputValidation.ValidateMonth(month);

        var items = await budgets.ListAsync(month);

        return items.Select(b => new BudgetDto(
            b.Id,
            b.Month,
            Money.ToEuros(b.LimitCents),
            b.CategoryId,
            b.Category?.Name)).ToList();
    }

    public async Task<IReadOnlyList<BudgetStatusDto>> GetStatusAsync(
        DateOnly month)
    {
        InputValidation.ValidateMonth(month);

        var items = await budgets.ListAsync(month);

        if (items.Count == 0)
            return Array.Empty<BudgetStatusDto>();

        var monthlyTransactions = await transactions.ListAsync(
            new TransactionFilter(
                month, InputValidation.EndOfMonth(month)));

        return items.Select(b =>
        {
            var status = FinancialCalculator.CalculateBudgetStatus(
                b, monthlyTransactions);

            return new BudgetStatusDto(
                b.Id,
                b.Month,
                b.CategoryId,
                b.Category?.Name,
                status.Limit,
                status.ActualExpenses,
                status.Remaining,
                status.IsExceeded);
        }).ToList();
    }

    private async Task<Budget> FindAsync(int id)
    {
        return await budgets.GetAsync(id)
            ?? throw new InvalidOperationException(
                "Das Budget wurde nicht gefunden.");
    }
}
