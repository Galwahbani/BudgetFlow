namespace BudgetFlow.Application;

public sealed record ReportTotalsDto(
    decimal Income,
    decimal Expenses,
    decimal Balance);

public sealed record ReportMonthDto(
    DateOnly Month,
    ReportTotalsDto? Totals);

public sealed record ReportComparisonDto(
    ReportTotalsDto Current,
    ReportTotalsDto Previous,
    DateOnly CurrentStart,
    DateOnly CurrentEnd,
    DateOnly PreviousStart,
    DateOnly PreviousEnd);

public sealed record ReportAnalyticsDto(
    OverviewDto Overview,
    IReadOnlyList<ReportMonthDto> Months,
    ReportComparisonDto? Comparison,
    int AverageMonthCount,
    ReportTotalsDto? Average,
    bool IncludesFutureDates);
