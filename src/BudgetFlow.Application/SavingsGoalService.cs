using BudgetFlow.Domain;

namespace BudgetFlow.Application;

public class SavingsGoalService(
    ISavingsGoalRepository repository,
    ForecastService forecastService)
{
    public async Task CreateAsync(
        SavingsGoalInput input,
        DateOnly today)
    {
        Validate(input, today);

        var goal = new SavingsGoal(
            input.Name,
            ToCents(input.Target, false),
            ToCents(input.Initial, true),
            today,
            input.TargetDate,
            ToCents(input.Rate, true),
            input.Frequency,
            input.Priority);

        await repository.AddAsync(goal);
    }

    public async Task UpdateAsync(
        int id,
        SavingsGoalInput input)
    {
        var goal = await FindAsync(id);

        Validate(input, goal.StartDate);

        goal.Update(
            input.Name,
            ToCents(input.Target, false),
            ToCents(input.Initial, true),
            input.TargetDate,
            ToCents(input.Rate, true),
            input.Frequency,
            input.Priority);

        await repository.SaveAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await repository.DeleteAsync(await FindAsync(id));
    }

    public async Task AddContributionAsync(
        int goalId,
        decimal amount,
        DateOnly date,
        DateOnly today)
    {
        var goal = await FindAsync(goalId);

        ValidateDate(goal, date, today);

        goal.AddContribution(
            ToCents(amount, false), date, today);

        await repository.SaveAsync();
    }

    public async Task UpdateContributionAsync(
        int goalId,
        int contributionId,
        decimal amount,
        DateOnly date,
        DateOnly today)
    {
        var goal = await FindAsync(goalId);

        ValidateDate(goal, date, today);
        ValidateContribution(goal, contributionId);

        goal.UpdateContribution(
            contributionId,
            ToCents(amount, false),
            date,
            today);

        await repository.SaveAsync();
    }

    public async Task DeleteContributionAsync(
        int goalId,
        int contributionId)
    {
        var goal = await FindAsync(goalId);

        ValidateContribution(goal, contributionId);

        goal.RemoveContribution(contributionId);

        await repository.SaveAsync();
    }

    public async Task<SavingsPlanDto> GetPlanAsync(
        DateOnly today,
        decimal? manualCapacity = null)
    {
        long? capacity = manualCapacity.HasValue
            ? ToCents(manualCapacity.Value, true)
            : null;

        var forecast = await forecastService.GetAsync(today, 3);

        decimal? historical = forecast is null
            ? null
            : Math.Min(
                long.MaxValue / 100m,
                Math.Max(0m, forecast.MonthlyBalance));

        if (!capacity.HasValue && historical.HasValue)
        {
            capacity = (long)decimal.Floor(
                historical.Value * 100m);
        }

        var goals = await repository.ListAsync();

        var plan = SavingsCalculator.Calculate(
            goals, capacity, today);

        decimal requested = plan.RequestedNextMonthCents / 100m;

        decimal? monthlyCapacity = Euros(plan.CapacityCents);
        decimal? allocated = Euros(plan.AllocatedNextMonthCents);

        var items = plan.Goals.Select(p =>
        {
            var g = p.Goal;

            return new SavingsGoalDto(
                g.Id,
                g.Name,
                Money.ToEuros(g.TargetCents),
                Money.ToEuros(g.InitialCents),
                Money.ToEuros(g.SavedCents),
                Money.ToEuros(g.RemainingCents),
                g.StartDate,
                g.TargetDate,
                Money.ToEuros(g.RateCents),
                g.Frequency,
                g.Priority,
                g.IsCompleted,
                p.MonthlyRateCents / 100m,
                Euros(p.NextMonthAllocationCents),
                p.EstimatedCompletionDate,
                Euros(p.RequiredMonthlyCents),
                p.MeetsDeadline,
                g.Contributions
                    .OrderByDescending(c => c.Date)
                    .ThenByDescending(c => c.Id)
                    .Select(c => new SavingsContributionDto(
                        c.Id,
                        Money.ToEuros(c.AmountCents),
                        c.Date))
                    .ToList());
        }).ToList();

        return new SavingsPlanDto(
            historical,
            monthlyCapacity,
            requested,
            allocated,
            monthlyCapacity - allocated,
            allocated.HasValue
                ? requested - allocated.Value
                : null,
            items);
    }

    private async Task<SavingsGoal> FindAsync(int id)
    {
        return await repository.GetAsync(id)
            ?? throw new InvalidOperationException(
                "Das Sparziel wurde nicht gefunden.");
    }

    private static void Validate(
        SavingsGoalInput input,
        DateOnly start)
    {
        if (string.IsNullOrWhiteSpace(input.Name) ||
            input.Name.Trim().Length > 100)
            throw new ArgumentException(
                "Bitte geben Sie einen Namen mit maximal 100 Zeichen ein.");

        if (input.Priority is < 1 or > 999)
            throw new ArgumentException(
                "Bitte wählen Sie eine Priorität zwischen 1 und 999.");

        if (!Enum.IsDefined(input.Frequency))
            throw new ArgumentException(
                "Bitte wählen Sie ein gültiges Sparintervall.");

        if (input.TargetDate.HasValue &&
            input.TargetDate.Value < start)
            throw new ArgumentException(
                "Das Zieldatum darf nicht vor dem Startdatum liegen.");
    }

    private static void ValidateDate(
        SavingsGoal goal,
        DateOnly date,
        DateOnly today)
    {
        if (date < goal.StartDate || date > today)
            throw new ArgumentException(
                "Das Beitragsdatum muss zwischen dem Startdatum und heute liegen.");
    }

    private static void ValidateContribution(
        SavingsGoal goal,
        int contributionId)
    {
        if (!goal.Contributions.Any(c => c.Id == contributionId))
            throw new InvalidOperationException(
                "Der Sparbeitrag wurde nicht gefunden.");
    }

    private static long ToCents(decimal amount, bool allowZero)
    {
        Money.ValidateEntryAmount(amount);
        if (allowZero && amount == 0)
            return 0;

        try
        {
            return Money.ToCents(amount);
        }
        catch (ArgumentException)
        {
            throw new ArgumentException(
                "Bitte geben Sie einen gültigen Betrag mit höchstens zwei Nachkommastellen ein.");
        }
    }

    private static decimal? Euros(long? cents)
        => cents.HasValue ? Money.ToEuros(cents.Value) : null;
}
