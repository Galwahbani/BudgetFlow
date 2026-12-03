using BudgetFlow.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BudgetFlow.Web.Pages.Categories;

public class IndexModel(
    CategoryService categoryService) : PageModel
{
    [BindProperty]
    public int? CategoryId { get; set; }

    [BindProperty]
    public string? Name { get; set; }

    [BindProperty]
    public int? CategoryType { get; set; }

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
                    "Vordefinierte Kategorien können nicht geändert werden.");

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
                "Bitte geben Sie einen Kategorienamen ein.");
        }

        if (!CategoryId.HasValue && CategoryType is not (0 or 1))
        {
            ModelState.AddModelError(
                nameof(CategoryType),
                "Bitte wählen Sie einen gültigen Kategorietyp.");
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
            await categoryService.DeleteAsync(id);

            return RedirectToPage();
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);

            await LoadAsync();

            return Page();
        }
    }

    private async Task LoadAsync()
    {
        Categories = await categoryService.ListAsync();
    }
}