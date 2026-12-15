using BudgetFlow.Application;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BudgetFlow.Web.Pages;

public class IndexModel(
    OverviewService overviewService,
    TransactionService transactionService,
    BudgetService budgetService) : PageModel
{
    public DateOnly Month { get; private set; }

    public IReadOnlyList<TransactionDto> RecentTransactions
        { get; private set; } = Array.Empty<TransactionDto>();

    public IReadOnlyList<BudgetStatusDto> Budgets
        { get; private set; } = Array.Empty<BudgetStatusDto>();


    public OverviewDto Overview { get; private set; } = null!;

    public DashboardOverviewDto Dashboard
        { get; private set; } = null!;


    public async Task OnGetAsync(int? month, int? year)
    {
        var today = DateTime.Today;

        Month = new DateOnly(today.Year, today.Month, 1);

        if (Request.Query.ContainsKey("month")
            || Request.Query.ContainsKey("year"))
        {
            if (ModelState.IsValid
                && month is >= 1 and <= 12
                && year is >= 1 and <= 9999
                && !(year == 9999 && month == 12))
            {
                Month = new DateOnly(
                    year.Value,
                    month.Value,
                    1);
            }
            else
            {
                ModelState.AddModelError(
                    string.Empty,
                    HttpContext.RequestServices.GetRequiredService<
                        Microsoft.Extensions.Localization.IStringLocalizer<
                            BudgetFlow.Web.SharedResource>>()
                        ["Bitte wähle einen gültigen Monat und ein gültiges Jahr."].Value);
            }
        }

        Dashboard = await overviewService
            .GetMonthlyDashboardAsync(
                Month, DateOnly.FromDateTime(today));

        Overview = Dashboard.Overview;

        Budgets = await budgetService.GetStatusAsync(Month);
        RecentTransactions = await transactionService.GetRecentForDashboardAsync();
    }
}
