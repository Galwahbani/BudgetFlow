using BudgetFlow.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BudgetFlow.Web.Pages.Reports;

public class IndexModel(
    OverviewService overviewService) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public int Year { get; set; } = DateTime.Today.Year;

    [BindProperty(SupportsGet = true)]
    public int Month { get; set; } = DateTime.Today.Month;

    [BindProperty(SupportsGet = true)]
    public string? ViewMode { get; set; } = "table";

    public OverviewDto? Overview { get; private set; }

    public async Task OnGetAsync()
    {
        if (ViewMode is not ("table" or "charts"))
            ViewMode = "table";

        if (Year is < 1 or > 9999)
        {
            ModelState.AddModelError(
                nameof(Year),
                "Bitte geben Sie ein gültiges Jahr ein.");
        }

        if (Month is < 0 or > 12)
        {
            ModelState.AddModelError(
                nameof(Month),
                "Bitte wählen Sie einen gültigen Zeitraum.");
        }

        if (!ModelState.IsValid)
            return;

        try
        {
            if (Month == 0)
            {
                Overview = await overviewService
                    .GetYearlyAsync(Year);
            }
            else
            {
                Overview = await overviewService
                    .GetMonthlyAsync(
                        new DateOnly(Year, Month, 1));
            }
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(
                string.Empty, ex.Message);
        }
    }
}