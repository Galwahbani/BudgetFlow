using System.Globalization;
using System.Security.Claims;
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

    [BindProperty, FromForm]
    public string? FilterSearch { get; set; }

    public TransactionDto? PendingDelete { get; private set; }

    // Keep at most one protected search per browser. The URL carries only
    // a random reference, which is also bound to the current account.
    private const int MaxRememberedSearchLength = 256;
    private const string SearchReference = "Transactions.Reference";
    private const string SearchValue = "Transactions.Search";

    private string SearchKey(Guid token) =>
        $"{User.FindFirstValue(ClaimTypes.NameIdentifier)}:{token:N}";

    private IActionResult ReturnToList()
    {
        Guid? searchToken = null;
        TempData.Remove(SearchReference);
        TempData.Remove(SearchValue);
        if (!string.IsNullOrWhiteSpace(FilterSearch) && FilterSearch.Length <= MaxRememberedSearchLength)
        {
            searchToken = Guid.NewGuid();
            TempData[SearchReference] = SearchKey(searchToken.Value);
            TempData[SearchValue] = FilterSearch;
        }

        return RedirectToPage(new { FilterFrom, FilterTo, FilterType, FilterCategoryId, searchToken });
    }

    public IReadOnlyList<CategoryDto> Categories { get; private set; }
        = Array.Empty<CategoryDto>();

    public IReadOnlyList<TransactionDto> Transactions { get; private set; }
        = Array.Empty<TransactionDto>();

    public Task<IActionResult> OnGetAsync(int? editId, Guid? searchToken)
    {
        if (searchToken is Guid token)
        {
            if (TempData.Peek(SearchReference) as string == SearchKey(token))
                FilterSearch = TempData.Peek(SearchValue) as string;
        }
        else
        {
            TempData.Remove(SearchReference);
            TempData.Remove(SearchValue);
        }

        return ShowAsync(editId);
    }

    public async Task<IActionResult> OnPostFilterAsync(int? editId)
    {
        if (editId.HasValue || Request.Query["mode"] == "new")
            return await ShowAsync(editId);

        if (!ModelState.IsValid || FilterSearch?.Length > MaxRememberedSearchLength)
            return await ShowAsync(null);

        return ReturnToList();
    }

    private async Task<IActionResult> ShowAsync(int? editId)
    {
        DateText = DateTime.Today.ToString(
            "yyyy-MM-dd", CultureInfo.InvariantCulture);

        await LoadAsync();

        if (editId.HasValue)
        {
            var transaction = await transactionService.GetAsync(
                editId.Value);

            if (transaction is null)
                return NotFound();

            TransactionId = transaction.Id;
            RestrictCategories(transaction.Type);

            AmountText = transaction.Amount.ToString(
                "0.00", BudgetFlow.Web.MoneyDisplay.Culture);

            DateText = transaction.Date.ToString(
                "yyyy-MM-dd", CultureInfo.InvariantCulture);

            CategoryId = transaction.CategoryId;
            Description = transaction.Description;
        }

        return Page();
    }

    private void RestrictCategories(int type)
    {
        Categories = Categories.Where(c => c.Type == type).ToArray();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Categories = await categoryService.ListAsync();
        if (TransactionId is int id)
        {
            var original = await transactionService.GetAsync(id);
            if (original is null)
                return NotFound();

            RestrictCategories(original.Type);
        }

        if (!BudgetFlow.Domain.MoneyInput.TryParse(
                AmountText, false, out var amount))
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

            return ReturnToList();
        }
        catch (Exception ex) when (
            ex is ArgumentException or InvalidOperationException)
        {
            ModelState.AddModelError(string.Empty, T(ex.Message));

            return Page();
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id, [FromForm] bool confirmed)
    {
        if (!confirmed || !ModelState.IsValid)
        {
            PendingDelete = await transactionService.GetAsync(id);
            if (PendingDelete is null)
                return NotFound();

            Categories = await categoryService.ListAsync();
            return Page();
        }

        try
        {
            await transactionService.DeleteAsync(id);

            return ReturnToList();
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

    private async Task LoadAsync()
    {
        Categories = await categoryService.ListAsync();

        DateOnly? from = null;
        DateOnly? to = null;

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

        try
        {
            var query = new TransactionQuery(from, to, FilterType, FilterCategoryId);

            Transactions = await transactionService.ListAsync(query);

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
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, T(ex.Message));
        }
    }
}