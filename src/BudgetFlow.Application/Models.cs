namespace BudgetFlow.Application;

public sealed record TransactionInput(
    decimal Amount,
    DateOnly Date,
    int CategoryId,
    int Type,
    string? Description = null);

public sealed record TransactionQuery(
    DateOnly? From = null,
    DateOnly? To = null,
    int? Type = null,
    int? CategoryId = null);

public sealed record TransactionDto(
    int Id,
    decimal Amount,
    DateOnly Date,
    int CategoryId,
    string CategoryName,
    int Type,
    string? Description);

public sealed record CategoryDto(
    int Id,
    string Name,
    int Type,
    bool IsPredefined);

public sealed record BudgetInput(
    DateOnly Month,
    decimal Limit,
    int? CategoryId = null);

public sealed record BudgetDto(
    int Id,
    DateOnly Month,
    decimal Limit,
    int? CategoryId,
    string? CategoryName);

public sealed record BudgetStatusDto(
    int BudgetId,
    DateOnly Month,
    int? CategoryId,
    string? CategoryName,
    decimal Limit,
    decimal ActualExpenses,
    decimal Remaining,
    bool IsExceeded)
{
    public bool IsAtLimit => ActualExpenses == Limit;
    public bool IsNearLimit => ActualExpenses < Limit && ActualExpenses >= 0.8m * Limit;

    // Keep the unrounded percentage for both views. Only the progress bar is capped.
    public decimal UtilizationPercent => Limit > 0m ? ActualExpenses * 100m / Limit : 0m;
    public decimal ProgressPercent => Math.Clamp(UtilizationPercent, 0m, 100m);

    // Increase precision only if rounding would falsely indicate a threshold.
    public int UtilizationDecimals
    {
        get
        {
            var value = UtilizationPercent;
            for (var digits = 1; digits < 28; digits++)
            {
                var rounded = decimal.Round(value, digits, MidpointRounding.ToEven);
                if (rounded == value || rounded is not (0m or 80m or 100m))
                    return digits;
            }

            return 28;
        }
    }
}

public sealed record CategoryExpenseDto(
    string CategoryName,
    decimal Expenses);

public sealed record MonthlyTotalsDto(
    int Month,
    decimal Income,
    decimal Expenses);

public sealed record OverviewDto(
    decimal Income,
    decimal Expenses,
    decimal Balance,
    IReadOnlyList<CategoryExpenseDto> CategoryExpenses,
    IReadOnlyList<MonthlyTotalsDto> MonthlyTotals);


public sealed record DailyBalanceDto(
    DateOnly Date,
    decimal Balance,
    decimal Income,
    decimal Expenses);

public sealed record DashboardOverviewDto(
    OverviewDto Overview,
    IReadOnlyList<DailyBalanceDto> DailyBalances,
    bool PulseEndpoint,
    bool IncludesFutureDates);
