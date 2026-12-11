using System.Globalization;
using BudgetFlow.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BudgetFlow.Web.Pages.Transactions;

public class IndexModel(
    TransactionService transactionService,
    CategoryService categoryService) : PageModel
{
    private string T(string key) =>
        HttpContext.RequestServices.GetRequiredService<
            Microsoft.Extensions.Localization.IStringLocalizer<
                BudgetFlow.Web.SharedResource>>()[key].Value;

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

    [BindProperty(SupportsGet = true)]
    public string? FilterSearch { get; set; }

    public IReadOnlyList<CategoryDto> Categories { get; private set; }
        = Array.Empty<CategoryDto>();

    public IReadOnlyList<TransactionDto> Transactions { get; private set; }
        = Array.Empty<TransactionDto>();

    public async Task<IActionResult> OnGetAsync(int? editId)
    {
        DateText = DateTime.Today.ToString(
            "yyyy-MM-dd", CultureInfo.InvariantCulture);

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
                "yyyy-MM-dd", CultureInfo.InvariantCulture);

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
                T("Bitte geben Sie einen gültigen Betrag ein."));
        }

        if (!TryParseDate(DateText, out var date))
        {
            ModelState.AddModelError(
                nameof(DateText),
                T("Bitte wählen Sie ein gültiges Datum."));
        }

        var category = Categories.FirstOrDefault(
            c => c.Id == CategoryId);

        if (category is null)
        {
            ModelState.AddModelError(
                nameof(CategoryId),
                T("Bitte wählen Sie eine Kategorie."));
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
            ModelState.AddModelError(string.Empty, T(ex.Message));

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
            ModelState.AddModelError(string.Empty, T(ex.Message));

            await LoadAsync();

            return Page();
        }
    }

    private static bool TryParseDate(
        string? value, out DateOnly date)
    {
        return DateOnly.TryParseExact(
            value?.Trim(),
            new[] { "yyyy-MM-dd", "dd.MM.yyyy" },
            CultureInfo.InvariantCulture,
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

                    FilterFrom = parsedFrom.ToString(
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture);

                    ModelState.Remove(nameof(FilterFrom));
                }
                else
                {
                    ModelState.AddModelError(
                        nameof(FilterFrom),
                        T("Bitte wählen Sie ein gültiges Startdatum."));
                }
            }

            if (!string.IsNullOrWhiteSpace(FilterTo))
            {
                if (TryParseDate(FilterTo, out var parsedTo))
                {
                    to = parsedTo;

                    FilterTo = parsedTo.ToString(
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture);

                    ModelState.Remove(nameof(FilterTo));
                }
                else
                {
                    ModelState.AddModelError(
                        nameof(FilterTo),
                        T("Bitte wählen Sie ein gültiges Enddatum."));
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

            if (applyFilters)
            {
                FilterSearch = FilterSearch?.Trim();

                if (!string.IsNullOrWhiteSpace(FilterSearch))
                {
                    var search = FilterSearch;

                    var text = HttpContext.RequestServices
                        .GetRequiredService<
                            Microsoft.Extensions.Localization.IStringLocalizer<
                                BudgetFlow.Web.SharedResource>>();

                    var matchingCategoryIds = Categories
                        .Where(c => CategoryLabels.Display(text, c)
                            .Contains(search, StringComparison.OrdinalIgnoreCase))
                        .Select(c => c.Id)
                        .ToHashSet();


                    Transactions = Transactions
                                                .Where(t =>
                            matchingCategoryIds.Contains(t.CategoryId)
                            || t.CategoryName.Contains(
                                search,
                                StringComparison.OrdinalIgnoreCase)
                            || (t.Description?.Contains(
                                search,
                                StringComparison.OrdinalIgnoreCase)
                                ?? false))
                        .ToArray();
                }
            }
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, T(ex.Message));
        }
    }
}