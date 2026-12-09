namespace BudgetFlow.Web.Design;

public static class CategoryVisuals
{
    public const string DefaultCategoryIcon =
        "M3 4h9l9 9-8 8-10-10z M7 8h.01";

    public static (string Icon, string Light, string Dark)?
        CategoryVisual(string? name) => name switch
    {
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

    public static string? VisualStyle(
        (string Icon, string Light, string Dark)? visual)
        => visual is { } design
            ? $"--bf-evo-category-light: {design.Light}; --bf-evo-category-dark: {design.Dark};"
            : null;
}
