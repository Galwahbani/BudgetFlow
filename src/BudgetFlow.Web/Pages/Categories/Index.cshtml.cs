using BudgetFlow.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BudgetFlow.Web.Pages.Categories;

public class IndexModel(
    CategoryService categoryService,
    TransactionService transactionService) : PageModel
{
    private string T(string key) =>
        HttpContext.RequestServices.GetRequiredService<
            Microsoft.Extensions.Localization.IStringLocalizer<
                BudgetFlow.Web.SharedResource>>()[key].Value;

    [BindProperty]
    public int? CategoryId { get; set; }

    [BindProperty]
    public string? Name { get; set; }

    [BindProperty]
    public int? CategoryType { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? Month { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? Year { get; set; }

    public DateOnly SelectedMonth { get; private set; }

    public DateOnly SelectedMonthEnd =>
        new DateOnly(
            SelectedMonth.Year,
            SelectedMonth.Month,
            DateTime.DaysInMonth(
                SelectedMonth.Year,
                SelectedMonth.Month));

    public IReadOnlyDictionary<int, decimal> MonthlyAmounts
        { get; private set; }
        = new Dictionary<int, decimal>();

    public decimal MonthlyIncome { get; private set; }

    public decimal MonthlyExpenses { get; private set; }

    public decimal AmountFor(int categoryId) =>
        MonthlyAmounts.TryGetValue(categoryId, out var amount)
            ? amount
            : 0m;

    public IReadOnlyList<CategoryDto> Categories { get; private set; }
        = Array.Empty<CategoryDto>();

    public async Task<IActionResult> OnGetAsync(int? editId)
    {
        await LoadAsync();

        if (editId.HasValue)
        {
            var category = Categories.FirstOrDefault(
                c => c.Id == editId.Value);

            if (category is null)
                return NotFound();

            if (category.IsPredefined)
            {
                ModelState.AddModelError(
                    string.Empty,
                    T("Vordefinierte Kategorien können nicht geändert werden."));

                return Page();
            }

            CategoryId = category.Id;
            Name = category.Name;
            CategoryType = category.Type;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadAsync();

        var name = Name?.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            ModelState.AddModelError(
                nameof(Name),
                T("Bitte geben Sie einen Kategorienamen ein."));
        }

        if (!CategoryId.HasValue && CategoryType is not (0 or 1))
        {
            ModelState.AddModelError(
                nameof(CategoryType),
                T("Bitte wählen Sie einen gültigen Kategorietyp."));
        }

        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(name))
            return Page();

        try
        {
            if (CategoryId.HasValue)
            {
                await categoryService.RenameAsync(
                    CategoryId.Value, name);
            }
            else
            {
                await categoryService.CreateAsync(
                    name, CategoryType.GetValueOrDefault());
            }

            return RedirectToPage(new
            {
                month = Month,
                year = Year
            });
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
        try
        {
            await categoryService.DeleteAsync(id);

            return RedirectToPage(new
            {
                month = Month,
                year = Year
            });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, T(ex.Message));

            await LoadAsync();

            return Page();
        }
    }

    private async Task LoadAsync()
    {
        Categories = await categoryService.ListAsync();

        var today = DateTime.Today;

        var month = Month ?? today.Month;
        var year = Year ?? today.Year;

        if (month is < 1 or > 12 ||
            year is < 1 or > 9999)
        {
            ModelState.AddModelError(
                string.Empty,
                T("Bitte wählen Sie einen gültigen Monat und ein gültiges Jahr."));

            month = today.Month;
            year = today.Year;
        }

        SelectedMonth = new DateOnly(year, month, 1);

        var transactions = await transactionService.ListAsync(
            new TransactionQuery(
                SelectedMonth,
                SelectedMonthEnd));

        MonthlyAmounts = transactions
            .GroupBy(t => t.CategoryId)
            .ToDictionary(
                group => group.Key,
                group => group.Sum(t => t.Amount));

        MonthlyIncome = transactions
            .Where(t => t.Type == 0)
            .Sum(t => t.Amount);

        MonthlyExpenses = transactions
            .Where(t => t.Type == 1)
            .Sum(t => t.Amount);
    }
}