namespace BudgetFlow.Domain;

public sealed record SavingsProjection(
    SavingsGoal Goal,
    decimal MonthlyRateCents,
    long? NextMonthAllocationCents,
    DateOnly? EstimatedCompletionDate,
    long? RequiredMonthlyCents,
    bool? MeetsDeadline);

public sealed record SavingsPlan(
    long? CapacityCents,
    decimal RequestedNextMonthCents,
    long? AllocatedNextMonthCents,
    IReadOnlyList<SavingsProjection> Goals);

public static class SavingsCalculator
{
    // Projections are limited to 100 years.
    public const int MaximumProjectionMonths = 1200;

    // Keep the last tenth of a percent for the exact completion threshold.
    public static decimal ProgressPercent(decimal amount, decimal target)
    {
        if (target <= 0m || amount <= 0m)
            return 0m;

        if (amount >= target)
            return 100m;

        var rounded = decimal.Round(
            amount / target * 100m, 1, MidpointRounding.AwayFromZero);

        return Math.Min(99.9m, rounded);
    }

    public static decimal MonthlyRate(SavingsGoal goal)
    {
        return goal.Frequency == SavingsFrequency.Weekly
            ? decimal.Floor(goal.RateCents * 52m / 12m)
            : goal.RateCents;
    }

    public static SavingsPlan Calculate(
        IEnumerable<SavingsGoal> goals,
        long? capacityCents,
        DateOnly today)
    {
        if (capacityCents < 0)
            throw new ArgumentException("Savings capacity cannot be negative.");

        var ordered = goals
            .OrderBy(g => g.Priority)
            .ThenBy(g => g.Id)
            .ToArray();

        var remaining = ordered
            .Select(g => g.RemainingCents)
            .ToArray();

        var rates = ordered
            .Select(MonthlyRate)
            .ToArray();

        var allocations = new long[ordered.Length];

        var estimatedDates = new DateOnly?[ordered.Length];

        decimal requested = 0;

        for (int i = 0; i < ordered.Length; i++)
        {
            requested += Math.Min(rates[i], remaining[i]);

            if (ordered[i].IsCompleted)
                estimatedDates[i] = CompletionDate(ordered[i]);
        }

        int currentMonth = today.Year * 12 + today.Month - 1;

        int lastMonth = Math.Min(
            currentMonth + MaximumProjectionMonths,
            9999 * 12 + 11);

        // Allocate each future month independently.
        // Completed goals release their allocation immediately.
        if (capacityCents.HasValue)
        {
            for (int m = currentMonth + 1; m <= lastMonth; m++)
            {
                if (remaining.All(r => r == 0))
                    break;

                var date = new DateOnly(
                    m / 12,
                    m % 12 + 1,
                    DateTime.DaysInMonth(m / 12, m % 12 + 1));

                long available = capacityCents.Value;
                bool changed = false;

                for (int i = 0; i < ordered.Length; i++)
                {
                    if (remaining[i] == 0 || available == 0)
                        continue;

                    long allocation = (long)Math.Min(
                        (decimal)available,
                        Math.Min(rates[i], remaining[i]));

                    remaining[i] -= allocation;
                    available -= allocation;

                    if (m == currentMonth + 1)
                        allocations[i] = allocation;

                    changed |= allocation > 0;

                    if (remaining[i] == 0)
                        estimatedDates[i] = date;
                }

                if (!changed)
                    break;
            }
        }

        var projections = new List<SavingsProjection>();

        for (int i = 0; i < ordered.Length; i++)
        {
            var goal = ordered[i];

            long? required = RequiredMonthlyRate(goal, today);

            bool? meetsDeadline = null;

            if (goal.TargetDate is { } deadline)
            {
                if (estimatedDates[i] is { } completion)
                    meetsDeadline = completion <= deadline;
                else if (deadline <= today)
                    meetsDeadline = false;
                else if (capacityCents.HasValue &&
                    deadline.Year * 12 + deadline.Month - 1 <= lastMonth)
                    meetsDeadline = false;
            }

            projections.Add(new SavingsProjection(
                goal,
                rates[i],
                capacityCents.HasValue ? allocations[i] : null,
                estimatedDates[i],
                required,
                meetsDeadline));
        }

        return new SavingsPlan(
            capacityCents,
            requested,
            capacityCents.HasValue ? allocations.Sum() : null,
            projections);
    }

    public static long? RequiredMonthlyRate(
        SavingsGoal goal,
        DateOnly today)
    {
        if (goal.TargetDate is not { } deadline)
            return null;

        if (goal.IsCompleted)
            return 0;

        if (deadline <= today)
            return null;

        int months =
            (deadline.Year - today.Year) * 12
            + deadline.Month - today.Month;

        // Contributions are projected at month-end.
        if (deadline.Day != DateTime.DaysInMonth(
            deadline.Year, deadline.Month))
            months--;

        if (months <= 0)
            return null;

        return (long)decimal.Ceiling(
            goal.RemainingCents / (decimal)months);
    }

    private static DateOnly CompletionDate(SavingsGoal goal)
    {
        decimal saved = goal.InitialCents;

        if (saved >= goal.TargetCents)
            return goal.StartDate;

        foreach (var contribution in goal.Contributions
            .OrderBy(c => c.Date)
            .ThenBy(c => c.Id))
        {
            saved += contribution.AmountCents;

            if (saved >= goal.TargetCents)
                return contribution.Date;
        }

        throw new InvalidOperationException(
            "Savings goal is not completed.");
    }
}
