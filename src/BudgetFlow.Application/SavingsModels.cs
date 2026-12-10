using BudgetFlow.Domain;

namespace BudgetFlow.Application;

public sealed record SavingsGoalInput(
    string Name,
    decimal Target,
    decimal Initial,
    DateOnly? TargetDate,
    decimal Rate,
    SavingsFrequency Frequency,
    int Priority);

public sealed record SavingsContributionDto(
    int Id,
    decimal Amount,
    DateOnly Date);

public sealed record SavingsGoalDto(
    int Id,
    string Name,
    decimal Target,
    decimal Initial,
    decimal Saved,
    decimal Remaining,
    DateOnly StartDate,
    DateOnly? TargetDate,
    decimal Rate,
    SavingsFrequency Frequency,
    int Priority,
    bool IsCompleted,
    decimal MonthlyRate,
    decimal? Allocation,
    DateOnly? EstimatedCompletionDate,
    decimal? RequiredMonthlyRate,
    bool? MeetsDeadline,
    IReadOnlyList<SavingsContributionDto> Contributions);

public sealed record SavingsPlanDto(
    decimal? HistoricalCapacity,
    decimal? MonthlyCapacity,
    decimal Requested,
    decimal? Allocated,
    decimal? Available,
    decimal? FundingGap,
    IReadOnlyList<SavingsGoalDto> Goals);
