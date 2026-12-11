using System.Globalization;
using System.Text.RegularExpressions;
using BudgetFlow.Application;
using BudgetFlow.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BudgetFlow.Web.Pages.Plan;

public sealed record GoalFields(SavingsGoalDto? Goal);

public class IndexModel(SavingsGoalService service) : PageModel
{
    private string T(string key) =>
        HttpContext.RequestServices.GetRequiredService<
            Microsoft.Extensions.Localization.IStringLocalizer<
                BudgetFlow.Web.SharedResource>>()[key].Value;

    [BindProperty(SupportsGet = true)]
    public string? Capacity { get; set; }

    public SavingsPlanDto Plan { get; private set; } = null!;

    public DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    public async Task OnGetAsync()
    {
        decimal? capacity = null;

        try
        {
            capacity = ReadCapacity();
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, T(ex.Message));
        }

        Plan = await service.GetPlanAsync(Today, capacity);
    }

    public Task<IActionResult> OnPostCreateAsync(
        string? name, string? target, string? initial,
        string? deadline, string? rate, string? frequency,
        string? priority)
        => ChangeAsync(() => service.CreateAsync(
            ReadGoal(name, target, initial, deadline,
                rate, frequency, priority), Today));

    public Task<IActionResult> OnPostEditAsync(
        int goalId, string? name, string? target, string? initial,
        string? deadline, string? rate, string? frequency,
        string? priority)
        => ChangeAsync(() => service.UpdateAsync(
            goalId, ReadGoal(name, target, initial, deadline,
                rate, frequency, priority)));

    public Task<IActionResult> OnPostDeleteAsync(int goalId)
        => ChangeAsync(() => service.DeleteAsync(goalId));

    public Task<IActionResult> OnPostAddContributionAsync(
        int goalId, string? amount, string? date)
        => ChangeAsync(() => service.AddContributionAsync(
            goalId, ReadMoney(amount, false), ReadDate(date), Today));

    public Task<IActionResult> OnPostEditContributionAsync(
        int goalId, int contributionId, string? amount, string? date)
        => ChangeAsync(() => service.UpdateContributionAsync(
            goalId, contributionId,
            ReadMoney(amount, false), ReadDate(date), Today));

    public Task<IActionResult> OnPostDeleteContributionAsync(
        int goalId, int contributionId)
        => ChangeAsync(() => service.DeleteContributionAsync(
            goalId, contributionId));

    private async Task<IActionResult> ChangeAsync(Func<Task> action)
    {
        decimal? capacity = null;

        try
        {
            capacity = ReadCapacity();

            if (ModelState.IsValid)
            {
                await action();

                return RedirectToPage(new { Capacity });
            }
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, T(ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, T(ex.Message));
        }

        Plan = await service.GetPlanAsync(Today, capacity);

        return Page();
    }

    private decimal? ReadCapacity()
        => string.IsNullOrWhiteSpace(Capacity)
            ? null
            : ReadMoney(Capacity, true);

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
        raw = raw?.Trim();

        if (string.IsNullOrEmpty(raw) ||
            !Regex.IsMatch(raw, @"^[0-9]+([.,][0-9]{1,2})?$") ||
            !decimal.TryParse(
                raw.Replace(',', '.'),
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out var amount) ||
            amount > long.MaxValue / 100m ||
            (!allowZero && amount == 0))
            throw new ArgumentException(
                "Bitte geben Sie einen gültigen Betrag mit höchstens zwei Nachkommastellen ein.");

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
