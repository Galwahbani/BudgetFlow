namespace BudgetFlow.Domain;

public class SavingsContribution
{
    public int Id { get; private set; }
    public int SavingsGoalId { get; private set; }
    public long AmountCents { get; private set; }
    public DateOnly Date { get; private set; }

    private SavingsContribution() { }

    internal SavingsContribution(long amountCents, DateOnly date)
    {
        Update(amountCents, date);
    }

    internal void Update(long amountCents, DateOnly date)
    {
        Money.ValidatePositive(amountCents);
        AmountCents = amountCents;
        Date = date;
    }
}
