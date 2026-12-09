namespace BudgetFlow.Web.Design;

public static class CategoryVisuals
{
    public const string DefaultCategoryIcon =
        "M3 4h9l9 9-8 8-10-10z M7 8h.01";

    public static (string Icon, string Light, string Dark)?
        CategoryVisual(string? name) => name switch
    {
        "Gehalt" => (
            "M3 7h18v13H3z M8 7V4h8v3 M3 12h18",
            "#117D65", "#9CE4C6"),

        "Sozialleistungen" => (
            "M19.5 12.572 12 20l-7.5-7.428A5 5 0 1 1 12 6.006a5 5 0 1 1 7.5 6.566Z M12 6l-3.293 3.293a2 2 0 0 0 0 2.828l.543.543c.69.69 1.81.69 2.5 0l1-1a3.182 3.182 0 0 1 4.5 0l2.25 2.25 M12.5 15.5l2 2 M15 13l2 2",
            "#117D65", "#9CE4C6"),

        "Sonstige Einnahmen" => (
            "M18 6L6 18M6 8v10h10",
            "#117D65", "#9CE4C6"),

        "Wohnen" => (
            "M3 10L12 3L21 10V21H15V14H9V21H3Z",
            "#3769C6", "#6696E8"),

        "Lebensmittel" => (
            "M3 10H21L19 21H5Z M8 10L11 3M16 10L13 3M9 14V17M15 14V17",
            "#117D80", "#64C5C0"),

        "Mobilität" => (
            "M5 17H19V9L16 5H8L5 9Z M5 10H19M7 17V20M17 17V20M8 13H9M15 13H16",
            "#276FA8", "#9BC9FA"),

        "Freizeit" => (
            "M4 5H17V13Q17 18 10.5 18Q4 18 4 13Z M17 7H20Q24 12 17 13M2 21H20",
            "#7957B2", "#B19BDF"),

        "Gesundheit" => (
            "M12 21S2 15 2 8Q3 1 9 5L12 8L15 5Q21 1 22 8Q22 15 12 21Z",
            "#A74865", "#F1A0B4"),

        "Sonstige Ausgaben" => (
            "M3 5H21V20H3Z M16 11H21V16H16Z",
            "#64748B", "#A9BAD3"),

        _ => null
    };

    public static (string Icon, string Light, string Dark)?
        TransactionVisual(
            string? categoryName,
            string? description)
    {
        if (categoryName == "Gesundheit"
            && description?.Contains(
                "Apotheke",
                StringComparison.OrdinalIgnoreCase) == true)
        {
            return (
                "M5 19a5 5 0 0 1 0-7L12 5a5 5 0 0 1 7 7l-7 7a5 5 0 0 1-7 0Z M8.5 8.5l7 7",
                "#A74865", "#F1A0B4");
        }

        return CategoryVisual(categoryName);
    }

    public static string? VisualStyle(
        (string Icon, string Light, string Dark)? visual)
        => visual is { } design
            ? $"--bf-evo-category-light: {design.Light}; --bf-evo-category-dark: {design.Dark};"
            : null;
}
