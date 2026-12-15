using BudgetFlow.Domain;

namespace BudgetFlow.Application;

/// <summary>
/// Reserved localized labels for predefined categories. Keep synchronized
/// with Category.* entries in the English and Arabic resource files.
/// </summary>
internal static class PredefinedCategoryAliases
{
    private static readonly Dictionary<string, string[]> Labels =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["Gehalt"] = new[] { "Gehalt", "Salary", "الراتب" },
            ["Sozialleistungen"] = new[] { "Sozialleistungen", "Social benefits", "المساعدات الاجتماعية" },
            ["Sonstige Einnahmen"] = new[] { "Sonstige Einnahmen", "Other income", "إيرادات أخرى" },
            ["Wohnen"] = new[] { "Wohnen", "Housing", "السكن" },
            ["Lebensmittel"] = new[] { "Lebensmittel", "Groceries", "المواد الغذائية" },
            ["Mobilität"] = new[] { "Mobilität", "Transport", "المواصلات" },
            ["Gesundheit"] = new[] { "Gesundheit", "Health", "الصحة" },
            ["Freizeit"] = new[] { "Freizeit", "Leisure", "الترفيه" },
            ["Sonstige Ausgaben"] = new[] { "Sonstige Ausgaben", "Other expenses", "مصروفات أخرى" },
        };

    internal static bool Conflicts(Category candidate, Category existing)
        => existing.IsPredefined && existing.Type == candidate.Type &&
           Labels.TryGetValue(
               existing.Name == "Sonstige"
                   ? (existing.Type == TransactionType.Income
                       ? "Sonstige Einnahmen" : "Sonstige Ausgaben")
                   : existing.Name,
               out var aliases) &&
           aliases.Any(alias => alias.Trim().ToUpperInvariant() == candidate.NameKey);
}
