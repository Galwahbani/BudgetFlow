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
    bool IsExceeded);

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
