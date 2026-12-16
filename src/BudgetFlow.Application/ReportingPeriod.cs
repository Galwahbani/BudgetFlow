namespace BudgetFlow.Application;

/// <summary>Calendar bounds shared by monthly views and yearly reports.</summary>
public static class ReportingPeriod
{
    public const int FirstYear = 1;
    public const int LastYear = 9999;
    public static DateOnly FirstMonth => DateOnly.MinValue;
    public static DateOnly LastMonth => new(LastYear, 12, 1);

    public static bool IsYear(int year) => year is >= FirstYear and <= LastYear;

    public static bool TryGetMonth(int? year, int? month, out DateOnly start)
    {
        if (year.HasValue && IsYear(year.Value) && month is >= 1 and <= 12)
        {
            start = new DateOnly(year.Value, month.Value, 1);
            return true;
        }

        start = default;
        return false;
    }
}
