using System.Globalization;
using System.Security.Claims;
using BudgetFlow.Application;
using BudgetFlow.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BudgetFlow.Web.Pages.Plan;

public sealed record GoalFields(SavingsGoalDto? Goal, bool Submitted);

public class IndexModel(SavingsGoalService service) : PageModel
{
    private string T(string key) =>
        HttpContext.RequestServices.GetRequiredService<
            Microsoft.Extensions.Localization.IStringLocalizer<
                BudgetFlow.Web.SharedResource>>()[key].Value;

    [BindProperty, FromForm]
    public string? Capacity { get; set; }
    private decimal? simulation;
    public string? AppliedCapacity => simulation?.ToString("0.##", MoneyDisplay.Culture);

    private string CapacityKey =>
        $"Plan.Capacity.{User.FindFirstValue(ClaimTypes.NameIdentifier)}";

    public bool CreatingGoal { get; private set; }
    public int? EditingGoalId { get; private set; }
    public int? ContributingToGoalId { get; private set; }
    public int? EditingContributionId { get; private set; }

    public SavingsPlanDto Plan { get; private set; } = null!;

    public DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    public Task OnGetAsync()
    {
        Capacity = TempData[CapacityKey] as string;
        return LoadPlanAsync();
    }

    public Task OnPostSimulateAsync() => LoadPlanAsync(showErrors: true);

    public Task<IActionResult> OnPostCreateAsync(
        string? name, string? target, string? initial,
        string? deadline, string? rate, string? frequency,
        string? priority)
    {
        CreatingGoal = true;
        return ChangeAsync(() => service.CreateAsync(
            ReadGoal(name, target, initial, deadline,
                rate, frequency, priority), Today));
    }

    public Task<IActionResult> OnPostEditAsync(
        int goalId, string? name, string? target, string? initial,
        string? deadline, string? rate, string? frequency,
        string? priority)
    {
        EditingGoalId = goalId;
        return ChangeAsync(() => service.UpdateAsync(
            goalId, ReadGoal(name, target, initial, deadline,
                rate, frequency, priority)));
    }

    public Task<IActionResult> OnPostDeleteAsync(int goalId)
        => ChangeAsync(() => service.DeleteAsync(goalId));

    public Task<IActionResult> OnPostAddContributionAsync(
        int goalId, string? amount, string? date)
    {
        ContributingToGoalId = goalId;
        return ChangeAsync(() => service.AddContributionAsync(
            goalId, ReadMoney(amount, false), ReadDate(date), Today));
    }

    public Task<IActionResult> OnPostEditContributionAsync(
        int goalId, int contributionId, string? amount, string? date)
    {
        ContributingToGoalId = goalId;
        EditingContributionId = contributionId;
        return ChangeAsync(() => service.UpdateContributionAsync(
            goalId, contributionId,
            ReadMoney(amount, false), ReadDate(date), Today));
    }

    public Task<IActionResult> OnPostDeleteContributionAsync(
        int goalId, int contributionId)
        => ChangeAsync(() => service.DeleteContributionAsync(
            goalId, contributionId));

    private async Task<IActionResult> ChangeAsync(Func<Task> action)
    {
        try
        {
            if (ModelState.IsValid)
                await action();
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, T(ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, T(ex.Message));
        }

        if (!ModelState.IsValid)
        {
            await LoadPlanAsync();
            return Page();
        }

        // Carry only a valid simulation through the redirect, never in the URL.
        if (ReadCapacity() is decimal capacity)
            TempData[CapacityKey] = capacity.ToString("0.##", MoneyDisplay.Culture);

        return RedirectToPage();
    }

    private async Task LoadPlanAsync(bool showErrors = false)
    {
        simulation = ReadCapacity(showErrors);
        Plan = await service.GetPlanAsync(Today, simulation);
    }

    private decimal? ReadCapacity(bool showErrors = false)
    {
        if (string.IsNullOrWhiteSpace(Capacity))
            return null;

        try
        {
            return ReadMoney(Capacity, true);
        }
        catch (ArgumentException ex)
        {
            if (showErrors)
                ModelState.AddModelError(nameof(Capacity), T(ex.Message));

            return null;
        }
    }

    private static SavingsGoalInput ReadGoal(
        string? name, string? target, string? initial,
        string? deadline, string? rate, string? frequency,
        string? priority)
    {
        var interval = frequency switch
        {
            "Monthly" => SavingsFrequency.Monthly,
            "Weekly" => SavingsFrequency.Weekly,
            _ => throw new ArgumentException(
                "Bitte wählen Sie ein gültiges Sparintervall.")
        };

        if (!int.TryParse(priority, out var order)
            || order is < 1 or > 999)
            throw new ArgumentException(
                "Bitte wählen Sie eine Priorität zwischen 1 und 999.");

        return new SavingsGoalInput(
            name ?? string.Empty,
            ReadMoney(target, false),
            ReadMoney(initial, true),
            string.IsNullOrWhiteSpace(deadline)
                ? null : ReadDate(deadline),
            ReadMoney(rate, true),
            interval,
            order);
    }

    private static decimal ReadMoney(string? raw, bool allowZero)
    {
        if (!MoneyInput.TryParse(raw, allowZero, out var amount))
            throw new ArgumentException(
                "Bitte geben Sie einen gültigen Betrag mit höchstens zwei Nachkommastellen ein.");

        Money.ValidateEntryAmount(amount);
        return amount;
    }

    private static DateOnly ReadDate(string? value)
    {
        if (!DateOnly.TryParseExact(
            value, "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var date))
            throw new ArgumentException(
                "Bitte geben Sie ein gültiges Datum ein.");

        return date;
    }
}
