using BudgetFlow.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BudgetFlow.Web.Pages.Forecast;

public class IndexModel(
    ForecastService forecastService) : PageModel
{
    private string T(string key) =>
        HttpContext.RequestServices.GetRequiredService<
            Microsoft.Extensions.Localization.IStringLocalizer<
                BudgetFlow.Web.SharedResource>>()[key].Value;

    [BindProperty(SupportsGet = true)]
    public int ForecastMonths { get; set; } = 6;

    public ForecastDto? Forecast { get; private set; }

    public async Task OnGetAsync()
    {
        if (ForecastMonths is not (3 or 6 or 12))
        {
            ModelState.AddModelError(
                nameof(ForecastMonths),
                T("Bitte wählen Sie 3, 6 oder 12 Monate."));
        }

        if (!ModelState.IsValid)
            return;

        try
        {
            Forecast = await forecastService.GetAsync(
                DateOnly.FromDateTime(DateTime.Today),
                ForecastMonths);
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(
                string.Empty, T(ex.Message));
        }
    }
}