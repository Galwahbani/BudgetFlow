namespace BudgetFlow.Domain;

/// <summary>
/// Represents a predefined or user-defined transaction category.
/// </summary>
public class Category
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string NameKey { get; private set; } = string.Empty;
    public TransactionType Type { get; private set; }
    public bool IsPredefined { get; private set; }

    // Required for database materialization.
    private Category() { }

    public Category(string name, TransactionType type,
        bool isPredefined = false)
    {
        if (!Enum.IsDefined(type))
            throw new ArgumentException("Invalid transaction type.");

        Type = type;
        IsPredefined = isPredefined;
        SetName(name);
    }

    public void Rename(string name)
    {
        if (IsPredefined)
            throw new InvalidOperationException(
                "Predefined categories cannot be renamed.");

        SetName(name);
    }

    private void SetName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
        NameKey = Name.ToUpperInvariant();
    }
}
