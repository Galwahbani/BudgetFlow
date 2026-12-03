using System.Globalization;
using BudgetFlow.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BudgetFlow.Web.Pages.Transactions;

public class IndexModel(
    TransactionService transactionService,
    CategoryService categoryService) : PageModel
{
    private static readonly CultureInfo GermanCulture =
        CultureInfo.GetCultureInfo("de-DE");

    [BindProperty]
    public int? TransactionId { get; set; }

    [BindProperty]
    public string? AmountText { get; set; }

    [BindProperty]
    public string? DateText { get; set; }

    [BindProperty]
    public int? CategoryId { get; set; }

    [BindProperty]
    public string? Description { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? FilterFrom { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? FilterTo { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? FilterType { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? FilterCategoryId { get; set; }

    public IReadOnlyList<CategoryDto> Categories { get; private set; }
        = Array.Empty<CategoryDto>();

    public IReadOnlyList<TransactionDto> Transactions { get; private set; }
        = Array.Empty<TransactionDto>();

    public async Task<IActionResult> OnGetAsync(int? editId)
    {
        DateText = DateTime.Today.ToString(
            "dd.MM.yyyy", GermanCulture);

        await LoadAsync(applyFilters: true);

        if (editId.HasValue)
        {
            var transaction = await transactionService.GetAsync(
                editId.Value);

            if (transaction is null)
                return NotFound();

            TransactionId = transaction.Id;

            AmountText = transaction.Amount.ToString(
                "0.00", GermanCulture);

            DateText = transaction.Date.ToString(
                "dd.MM.yyyy", GermanCulture);

            CategoryId = transaction.CategoryId;
            Description = transaction.Description;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadAsync();

        if (!decimal.TryParse(
                AmountText?.Trim(),
                NumberStyles.AllowDecimalPoint |
                NumberStyles.AllowLeadingSign,
                GermanCulture,
                out var amount))
        {
            ModelState.AddModelError(
                nameof(AmountText),
                "Bitte geben Sie einen gültigen Betrag ein.");
        }

        if (!TryParseDate(DateText, out var date))
        {
            ModelState.AddModelError(
                nameof(DateText),
                "Bitte geben Sie ein gültiges Datum im Format TT.MM.JJJJ ein.");
        }

        var category = Categories.FirstOrDefault(
            c => c.Id == CategoryId);

        if (category is null)
        {
            ModelState.AddModelError(
                nameof(CategoryId),
                "Bitte wählen Sie eine Kategorie.");
        }

        if (!ModelState.IsValid || category is null)
            return Page();

        try
        {
            var input = new TransactionInput(
                amount,
                date,
                category.Id,
                category.Type,
                Description);

            if (TransactionId.HasValue)
            {
                await transactionService.UpdateAsync(
                    TransactionId.Value, input);
            }
            else
            {
                await transactionService.CreateAsync(input);
            }

            return RedirectToPage();
        }
        catch (Exception ex) when (
            ex is ArgumentException or InvalidOperationException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);

            return Page();
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        try
        {
            await transactionService.DeleteAsync(id);

            return RedirectToPage();
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);

            await LoadAsync();

            return Page();
        }
    }

    private static bool TryParseDate(
        string? value, out DateOnly date)
    {
        return DateOnly.TryParseExact(
            value?.Trim(),
            "dd.MM.yyyy",
            GermanCulture,
            DateTimeStyles.None,
            out date);
    }

    private async Task LoadAsync(bool applyFilters = false)
    {
        Categories = await categoryService.ListAsync();

        DateOnly? from = null;
        DateOnly? to = null;

        if (applyFilters)
        {
            if (!string.IsNullOrWhiteSpace(FilterFrom))
            {
                if (TryParseDate(FilterFrom, out var parsedFrom))
                {
                    from = parsedFrom;
                }
                else
                {
                    ModelState.AddModelError(
                        nameof(FilterFrom),
                        "Ungültiges Startdatum. Bitte verwenden Sie TT.MM.JJJJ.");
                }
            }

            if (!string.IsNullOrWhiteSpace(FilterTo))
            {
                if (TryParseDate(FilterTo, out var parsedTo))
                {
                    to = parsedTo;
                }
                else
                {
                    ModelState.AddModelError(
                        nameof(FilterTo),
                        "Ungültiges Enddatum. Bitte verwenden Sie TT.MM.JJJJ.");
                }
            }

            if (!ModelState.IsValid)
                return;
        }

        try
        {
            var query = applyFilters
                ? new TransactionQuery(
                    from,
                    to,
                    FilterType,
                    FilterCategoryId)
                : new TransactionQuery();

            Transactions = await transactionService.ListAsync(query);
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }
    }
}