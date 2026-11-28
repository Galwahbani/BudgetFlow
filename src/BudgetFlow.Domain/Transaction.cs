namespace BudgetFlow.Domain;

/// <summary>
/// Represents an income or expense assigned to a category.
/// </summary>
public class Transaction
{
    public int Id { get; private set; }
    public long AmountCents { get; private set; }
    public DateOnly Date { get; private set; }
    public int CategoryId { get; private set; }
    public Category Category { get; private set; } = null!;
    public string? Description { get; private set; }

    public TransactionType Type => Category.Type;

    // Required for database materialization.
    private Transaction() { }

    public Transaction(long amountCents, DateOnly date,
        Category category, string? description = null)
    {
        ArgumentNullException.ThrowIfNull(category);
        SetValues(amountCents, date, category, description);
    }

    public void Update(long amountCents, DateOnly date,
        Category category, string? description = null)
    {
        ArgumentNullException.ThrowIfNull(category);

        if (category.Type != Type)
            throw new InvalidOperationException(
                "The transaction type cannot be changed.");

        SetValues(amountCents, date, category, description);
    }

    private void SetValues(long amountCents, DateOnly date,
        Category category, string? description)
    {
        Money.ValidatePositive(amountCents);

        AmountCents = amountCents;
        Date = date;
        Category = category;
        CategoryId = category.Id;
        Description = string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();
    }
}
