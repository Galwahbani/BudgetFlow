using BudgetFlow.Domain;

namespace BudgetFlow.Application;

/// <summary>
/// Manages categories and protects referenced and predefined data.
/// </summary>
public class CategoryService(ICategoryRepository categories)
{
    public async Task CreateAsync(string name, int type)
    {
        ValidateName(name);

        var category = new Category(
            name, InputValidation.ParseType(type));

        if (await categories.ExistsNameAsync(
            category.NameKey, category.Type))
            throw new InvalidOperationException(
                "Diese Kategorie existiert bereits.");

        await EnsureNoTranslatedConflictAsync(category);

        await categories.AddAsync(category);
    }

    public async Task RenameAsync(int id, string name)
    {
        var category = await FindAsync(id);

        EnsureEditable(category);
        ValidateName(name);

        var candidate = new Category(name, category.Type);

        if (await categories.ExistsNameAsync(
            candidate.NameKey, category.Type, id))
            throw new InvalidOperationException(
                "Diese Kategorie existiert bereits.");

        await EnsureNoTranslatedConflictAsync(candidate);

        category.Rename(candidate.Name);

        await categories.UpdateAsync(category);
    }

    public async Task DeleteAsync(int id)
    {
        var category = await FindAsync(id);

        EnsureEditable(category);

        if (await categories.IsReferencedAsync(id))
            throw new InvalidOperationException(
                "Die Kategorie wird noch verwendet " +
                "und kann nicht gelöscht werden.");

        await categories.DeleteAsync(category);
    }

    public async Task<IReadOnlyList<CategoryDto>> ListAsync()
    {
        var items = await categories.ListAsync();

        return items.Select(c => new CategoryDto(
            c.Id, c.Name, (int)c.Type, c.IsPredefined)).ToList();
    }

    private async Task EnsureNoTranslatedConflictAsync(Category candidate)
    {
        var existing = await categories.ListAsync();
        if (existing.Any(category => PredefinedCategoryAliases.Conflicts(candidate, category)))
            throw new InvalidOperationException("Diese Kategorie existiert bereits.");
    }

    private async Task<Category> FindAsync(int id)
    {
        return await categories.GetAsync(id)
            ?? throw new InvalidOperationException(
                "Die Kategorie wurde nicht gefunden.");
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Bitte geben Sie einen Kategorienamen ein.");
    }

    private static void EnsureEditable(Category category)
    {
        if (category.IsPredefined)
            throw new InvalidOperationException(
                "Vordefinierte Kategorien können nicht geändert werden.");
    }
}
