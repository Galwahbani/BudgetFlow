namespace BudgetFlow.Domain;

/// <summary>
/// A savings target with confirmed contributions.
/// Contributions are not financial transactions.
/// </summary>
public class SavingsGoal
{
    private readonly List<SavingsContribution> _contributions = new();

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public long TargetCents { get; private set; }
    public long InitialCents { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly? TargetDate { get; private set; }
    public long RateCents { get; private set; }
    public SavingsFrequency Frequency { get; private set; }
    public int Priority { get; private set; }

    public IReadOnlyCollection<SavingsContribution> Contributions
        => _contributions.AsReadOnly();

    public long SavedCents
        => checked(InitialCents + _contributions.Sum(c => c.AmountCents));

    public long RemainingCents
        => Math.Max(0, TargetCents - SavedCents);

    public bool IsCompleted => SavedCents >= TargetCents;

    private SavingsGoal() { }

    public SavingsGoal(
        string name,
        long targetCents,
        long initialCents,
        DateOnly startDate,
        DateOnly? targetDate,
        long rateCents,
        SavingsFrequency frequency,
        int priority)
    {
        if (startDate == default)
            throw new ArgumentException("Invalid start date.");

        StartDate = startDate;

        Update(name, targetCents, initialCents,
            targetDate, rateCents, frequency, priority);
    }

    public void Update(
        string name,
        long targetCents,
        long initialCents,
        DateOnly? targetDate,
        long rateCents,
        SavingsFrequency frequency,
        int priority)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        name = name.Trim();

        if (name.Length > 100)
            throw new ArgumentException("Name is too long.");

        Money.ValidatePositive(targetCents);

        if (initialCents < 0)
            throw new ArgumentException("Initial savings cannot be negative.");

        if (rateCents < 0)
            throw new ArgumentException("Savings rate cannot be negative.");

        if (targetDate.HasValue && targetDate.Value < StartDate)
            throw new ArgumentException("Invalid target date.");

        if (!Enum.IsDefined(frequency))
            throw new ArgumentException("Invalid savings frequency.");

        if (priority is < 1 or > 999)
            throw new ArgumentException("Invalid priority.");

        ValidateTotal(
            initialCents,
            _contributions.Sum(c => (decimal)c.AmountCents));

        Name = name;
        TargetCents = targetCents;
        InitialCents = initialCents;
        TargetDate = targetDate;
        RateCents = rateCents;
        Frequency = frequency;
        Priority = priority;
    }

    public SavingsContribution AddContribution(
        long amountCents, DateOnly date, DateOnly today)
    {
        Money.ValidatePositive(amountCents);
        ValidateDate(date, today);
        ValidateTotal(SavedCents, amountCents);

        var contribution = new SavingsContribution(amountCents, date);
        _contributions.Add(contribution);

        return contribution;
    }

    public void UpdateContribution(
        int id, long amountCents, DateOnly date, DateOnly today)
    {
        var contribution = FindContribution(id);

        Money.ValidatePositive(amountCents);
        ValidateDate(date, today);
        ValidateTotal(SavedCents - contribution.AmountCents, amountCents);

        contribution.Update(amountCents, date);
    }

    public void RemoveContribution(int id)
        => _contributions.Remove(FindContribution(id));

    private SavingsContribution FindContribution(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid contribution ID.");

        return _contributions.SingleOrDefault(c => c.Id == id)
            ?? throw new InvalidOperationException("Contribution not found.");
    }

    private void ValidateDate(DateOnly date, DateOnly today)
    {
        if (date < StartDate || date > today)
            throw new ArgumentException("Invalid contribution date.");
    }

    private static void ValidateTotal(long current, decimal additional)
    {
        if (current + additional > long.MaxValue)
            throw new ArgumentException("Savings total is too large.");
    }
}
