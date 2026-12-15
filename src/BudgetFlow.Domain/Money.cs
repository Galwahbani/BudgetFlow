namespace BudgetFlow.Domain;

/// <summary>
/// Validates and converts monetary amounts without floating-point errors.
/// </summary>
public static class Money
{
    public const decimal MaximumEntryAmount = 1_000_000m;

    public static void ValidateEntryAmount(decimal amount)
    {
        if (amount > MaximumEntryAmount)
            throw new ArgumentException("Ein Einzelbetrag darf höchstens 1.000.000 Euro betragen.");
    }

    public static long ToCents(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive.");

        int scale = (decimal.GetBits(amount)[3] >> 16) & 0xFF;

        if (scale > 2)
            throw new ArgumentException("Only two decimal places are allowed.");

        if (amount > long.MaxValue / 100m)
            throw new ArgumentException("Amount is too large.");

        return (long)(amount * 100m);
    }

    public static decimal ToEuros(long cents)
    {
        return cents / 100m;
    }

    public static void ValidatePositive(long cents)
    {
        if (cents <= 0)
            throw new ArgumentException("Amount must be positive.");
    }
}
