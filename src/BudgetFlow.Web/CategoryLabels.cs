using BudgetFlow.Application;
using Microsoft.Extensions.Localization;

namespace BudgetFlow.Web;

public static class CategoryLabels
{
    public static string Display(
        IStringLocalizer<SharedResource> text,
        CategoryDto category)
    {
        if (!category.IsPredefined)
            return category.Name;

        var translated = text["Category." + category.Name];

        return translated.ResourceNotFound
            ? category.Name
            : translated.Value;
    }

    public static string ForId(
        IStringLocalizer<SharedResource> text,
        IEnumerable<CategoryDto> categories,
        int? id,
        string fallback)
    {
        var category = categories.FirstOrDefault(c => c.Id == id);

        return category is null
            ? fallback
            : Display(text, category);
    }

    public static string ForExpense(
        IStringLocalizer<SharedResource> text,
        IEnumerable<CategoryDto> categories,
        string name)
    {
        var category = categories.FirstOrDefault(
            c => c.Type == 1 && c.Name == name);

        return category is null
            ? name
            : Display(text, category);
    }
}
