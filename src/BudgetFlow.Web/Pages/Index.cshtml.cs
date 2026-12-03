using BudgetFlow.Application;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BudgetFlow.Web.Pages;

public class IndexModel(OverviewService overviewService) : PageModel
{
    public DateOnly Month { get; private set; }

    public OverviewDto Overview { get; private set; } = null!;

    public async Task OnGetAsync()
    {
        var today = DateTime.Today;

        Month = new DateOnly(today.Year, today.Month, 1);

        Overview = await overviewService.GetMonthlyAsync(Month);
    }
}