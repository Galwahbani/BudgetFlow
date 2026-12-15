namespace BudgetFlow.Application;

/// <summary>Advisory comparisons only; existing spending-limit rules remain unchanged.</summary>
public sealed record BudgetPlanningWarnings(
    decimal IncomeGap, decimal CategoryGap)
{
    public static BudgetPlanningWarnings Calculate(
        decimal recordedIncome, IEnumerable<BudgetStatusDto> budgets)
    {
        var items = budgets.ToList();
        var overall = items.SingleOrDefault(b => b.CategoryId == null);
        if (overall is null)
            return new(0m, 0m);

        var categoryTotal = items.Where(b => b.CategoryId.HasValue)
            .Sum(b => b.Limit);

        return new(
            Math.Max(0m, overall.Limit - recordedIncome),
            Math.Max(0m, categoryTotal - overall.Limit));
    }
}