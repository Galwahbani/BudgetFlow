namespace BudgetFlow.Application;

public sealed record ForecastMonthDto(
    DateOnly Month,
    decimal Income,
    decimal Expenses,
    decimal Balance,
    decimal CumulativeBalance);

public sealed record ForecastDto(
    DateOnly HistoryStart,
    DateOnly HistoryEnd,
    decimal AverageIncome,
    decimal AverageExpenses,
    decimal MonthlyBalance,
    decimal CumulativeBalance,
    IReadOnlyList<ForecastMonthDto> Months);