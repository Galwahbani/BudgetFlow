using BudgetFlow.Domain;

namespace BudgetFlow.Application;

/// <summary>
/// Validates inputs and provides German error messages.
/// </summary>
internal static class InputValidation
{
    public static long ToCents(decimal amount)
    {
        try
        {
            return Money.ToCents(amount);
        }
        catch (ArgumentException)
        {
            throw new ArgumentException(
                "Bitte geben Sie einen gültigen positiven Betrag " +
                "mit höchstens zwei Nachkommastellen ein.");
        }
    }

    public static TransactionType ParseType(int type)
    {
        if (type is not (0 or 1))
            throw new ArgumentException("Ungültiger Transaktionstyp.");

        return (TransactionType)type;
    }

    public static void ValidateDate(DateOnly date)
    {
        if (date == default)
            throw new ArgumentException(
                "Bitte geben Sie ein gültiges Datum ein.");
    }

    public static void ValidateMonth(DateOnly month)
    {
        // January 0001 is a valid month even though its first day equals default(DateOnly).
        if (month.Day != 1)
            throw new ArgumentException("Ungültiger Monat.");
    }

    public static DateOnly EndOfMonth(DateOnly month)
    {
        ValidateMonth(month);

        return new DateOnly(
            month.Year,
            month.Month,
            DateTime.DaysInMonth(month.Year, month.Month));
    }
}
