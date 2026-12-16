using BudgetFlow.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BudgetFlow.Web.Pages.Reports;

public class IndexModel(
    OverviewService overviewService) : PageModel
{
    private string T(string key) =>
        HttpContext.RequestServices.GetRequiredService<
            Microsoft.Extensions.Localization.IStringLocalizer<
                BudgetFlow.Web.SharedResource>>()[key].Value;

    [BindProperty(SupportsGet = true)]
    public int Year { get; set; } = DateTime.Today.Year;

    [BindProperty(SupportsGet = true)]
    public int Month { get; set; } = DateTime.Today.Month;

    [BindProperty(SupportsGet = true)]
    public string? ViewMode { get; set; } = "table";

    public OverviewDto? Overview { get; private set; }

    public ReportAnalyticsDto? Analytics { get; private set; }

    public async Task OnGetAsync()
    {
        if (ViewMode is not ("table" or "charts"))
            ViewMode = "table";

        if (!ReportingPeriod.IsYear(Year))
        {
            ModelState.AddModelError(
                nameof(Year),
                T("Bitte geben Sie ein gültiges Jahr ein."));
        }

        if (Month is < 0 or > 12)
        {
            ModelState.AddModelError(
                nameof(Month),
                T("Bitte wählen Sie einen gültigen Zeitraum."));
        }

        if (!ModelState.IsValid)
            return;

        try
        {
            Analytics = await overviewService.GetReportAnalyticsAsync(
                Year, Month, DateOnly.FromDateTime(DateTime.Today));

            Overview = Analytics.Overview;
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(
                string.Empty, T(ex.Message));
        }
    }
}