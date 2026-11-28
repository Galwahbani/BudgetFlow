namespace BudgetFlow.Domain;

/// <summary>
/// Represents an overall or category-specific monthly spending limit.
/// </summary>
public class Budget
{
    public int Id { get; private set; }
    public DateOnly Month { get; private set; }
    public long LimitCents { get; private set; }
    public int? CategoryId { get; private set; }
    public Category? Category { get; private set; }

    // Required for database materialization.
    private Budget() { }

    public Budget(DateOnly month, long limitCents,
        Category? category = null)
    {
        if (month.Day != 1)
            throw new ArgumentException(
                "Budget month must begin on the first day.");

        if (category is not null &&
            category.Type != TransactionType.Expense)
            throw new ArgumentException(
                "Budgets require an expense category.");

        Month = month;
        Category = category;
        CategoryId = category?.Id;

        UpdateLimit(limitCents);
    }

    public void UpdateLimit(long limitCents)
    {
        Money.ValidatePositive(limitCents);
        LimitCents = limitCents;
    }
}
