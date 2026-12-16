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
    IReadOnlyList<SavingsContributionDto> Contributions)
{
    public decimal Covered => Math.Min(Saved, Target);
    public decimal Surplus => Saved - Covered;
    public decimal ProgressPercent => SavingsCalculator.ProgressPercent(Saved, Target);
}

public sealed record SavingsPlanDto(
    decimal? HistoricalCapacity,
    decimal? MonthlyCapacity,
    decimal Requested,
    decimal? Allocated,
    decimal? Available,
    decimal? FundingGap,
    IReadOnlyList<SavingsGoalDto> Goals)
{
    public decimal Saved => Goals.Sum(g => g.Saved);
    public decimal Target => Goals.Sum(g => g.Target);

    // Extra savings belong to their own goal and cannot cover another goal.
    public decimal Covered => Goals.Sum(g => g.Covered);
    public decimal Surplus => Goals.Sum(g => g.Surplus);
    public int CompletedCount => Goals.Count(g => g.IsCompleted);
    public int ActiveCount => Goals.Count - CompletedCount;
    public decimal ProgressPercent => SavingsCalculator.ProgressPercent(Covered, Target);
    public decimal AllocatedPercent => SavingsCalculator.ProgressPercent(
        Allocated ?? 0m, MonthlyCapacity ?? 0m);
}
