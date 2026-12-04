using BudgetFlow.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BudgetFlow.Web.Pages.Forecast;

public class IndexModel(
    ForecastService forecastService) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public int ForecastMonths { get; set; } = 6;

    public ForecastDto? Forecast { get; private set; }

    public async Task OnGetAsync()
    {
        if (ForecastMonths is not (3 or 6 or 12))
        {
            ModelState.AddModelError(
                nameof(ForecastMonths),
                "Bitte wählen Sie 3, 6 oder 12 Monate.");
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
                string.Empty, ex.Message);
        }
    }
}