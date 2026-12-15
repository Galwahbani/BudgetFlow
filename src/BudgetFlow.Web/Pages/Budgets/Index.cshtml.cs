using System.Globalization;
using BudgetFlow.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BudgetFlow.Web.Pages.Budgets;

public class IndexModel(
    BudgetService budgetService,
    CategoryService categoryService,
    OverviewService overviewService) : PageModel
{
    private string T(string key) =>
        HttpContext.RequestServices.GetRequiredService<
            Microsoft.Extensions.Localization.IStringLocalizer<
                BudgetFlow.Web.SharedResource>>()[key].Value;

    [BindProperty(SupportsGet = true)]
    public string? MonthText { get; set; }

    [BindProperty]
    public int? BudgetId { get; set; }

    [BindProperty]
    public string? LimitText { get; set; }

    [BindProperty]
    public int? CategoryId { get; set; }

    public IReadOnlyList<CategoryDto> Categories { get; private set; }
        = Array.Empty<CategoryDto>();

    public IReadOnlyList<BudgetStatusDto> Budgets { get; private set; }
        = Array.Empty<BudgetStatusDto>();

    public BudgetPlanningWarnings PlanningWarnings { get; private set; } = new(0m, 0m);

    public async Task<IActionResult> OnGetAsync(
        int? editId,
        int? selectedMonth = null,
        int? selectedYear = null)
    {
        if (Request.Query.ContainsKey("selectedMonth")
            || Request.Query.ContainsKey("selectedYear"))
        {
            if (selectedMonth is not (>= 1 and <= 12)
                || selectedYear is not (>= 1 and <= 9999))
            {
                MonthText = null;

                ModelState.AddModelError(
                    nameof(MonthText),
                    T("Bitte wählen Sie einen gültigen Monat und ein gültiges Jahr."));

                return Page();
            }

            MonthText = new DateOnly(
                selectedYear.Value,
                selectedMonth.Value,
                1).ToString(
                    "MM.yyyy",
                    CultureInfo.InvariantCulture);

            ModelState.Remove(nameof(MonthText));
        }

        MonthText ??= DateTime.Today.ToString(
            "MM.yyyy", CultureInfo.InvariantCulture);

        if (!await LoadAsync())
            return Page();

        if (editId.HasValue)
        {
            var budget = Budgets.FirstOrDefault(
                b => b.BudgetId == editId.Value);

            if (budget is null)
                return NotFound();

            BudgetId = budget.BudgetId;
            CategoryId = budget.CategoryId;

            LimitText = budget.Limit.ToString(
                "0.00", BudgetFlow.Web.MoneyDisplay.Culture);
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!await LoadAsync())
            return Page();

        if (!BudgetFlow.Domain.MoneyInput.TryParse(
                LimitText, false, out var limit))
        {
            ModelState.AddModelError(
                nameof(LimitText),
                T("Bitte geben Sie einen gültigen Budgetbetrag ein."));
        }

        if (!ModelState.IsValid)
            return Page();

        try
        {
            if (BudgetId.HasValue)
            {
                if (!Budgets.Any(b => b.BudgetId == BudgetId.Value))
                    return NotFound();

                await budgetService.UpdateLimitAsync(
                    BudgetId.Value, limit);
            }
            else
            {
                TryGetMonth(out var month);

                await budgetService.CreateAsync(
                    new BudgetInput(month, limit, CategoryId));
            }

            return RedirectToPage(new { MonthText });
        }
        catch (Exception ex) when (
            ex is ArgumentException or InvalidOperationException)
        {
            ModelState.AddModelError(string.Empty, T(ex.Message));

            return Page();
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        if (!await LoadAsync() || !ModelState.IsValid)
            return Page();

        if (!Budgets.Any(b => b.BudgetId == id))
            return NotFound();

        try
        {
            await budgetService.DeleteAsync(id);

            return RedirectToPage(new { MonthText });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, T(ex.Message));

            return Page();
        }
    }

    private bool TryGetMonth(out DateOnly month)
    {
        return DateOnly.TryParseExact(
            "01." + MonthText,
            "dd.MM.yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out month) && month != default;
    }

    private async Task<bool> LoadAsync()
    {
        var categories = await categoryService.ListAsync();

        Categories = categories
            .Where(c => c.Type == 1)
            .OrderBy(c => c.Name)
            .ToList();

        if (!TryGetMonth(out var month))
        {
            ModelState.AddModelError(
                nameof(MonthText),
                T("Bitte geben Sie einen gültigen Monat im Format MM.JJJJ ein."));

            return false;
        }

        Budgets = await budgetService.GetStatusAsync(month);
        if (Budgets.Any(b => b.CategoryId == null))
        {
            var overview = await overviewService.GetMonthlyAsync(month);
            PlanningWarnings = BudgetPlanningWarnings.Calculate(overview.Income, Budgets);
        }

        return true;
    }
}