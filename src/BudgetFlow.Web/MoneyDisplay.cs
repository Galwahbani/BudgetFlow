using System.Globalization;
using BudgetFlow.Application;

namespace BudgetFlow.Web;

/// <summary>
/// Provides language-aware monetary display while retaining EUR.
/// Does not change request culture or stored monetary values.
/// </summary>
public static class MoneyDisplay
{
    private static readonly CultureInfo German =
        CreateCulture("de-DE", true);

    private static readonly CultureInfo English =
        CreateCulture("en-GB", false);

    public static CultureInfo Culture =>
        CultureInfo.CurrentUICulture.Name is "en-GB" or "ar"
            ? English
            : German;

    private static CultureInfo CreateCulture(
        string name, bool german)
    {
        var culture =
            (CultureInfo)CultureInfo.GetCultureInfo(name).Clone();

        culture.NumberFormat.CurrencySymbol = "€";
        culture.NumberFormat.CurrencyDecimalDigits = 2;

        culture.NumberFormat.PercentPositivePattern =
            german ? 0 : 1;

        culture.NumberFormat.PercentNegativePattern =
            german ? 0 : 1;

        return CultureInfo.ReadOnly(culture);
    }

    // The accessible description and the visual label use the same localized number.
    public static string BudgetUtilization(BudgetStatusDto budget) =>
        budget.UtilizationPercent.ToString($"N{budget.UtilizationDecimals}", Culture);

    public static string PercentPoints(decimal value) =>
        (value / 100m).ToString("P1", Culture);

    public static string PercentSuffix =>
        Culture.Name == "de-DE" ? " %" : "%";

    public static string SignedCurrencyFormat =>
        Culture.Name == "de-DE"
            ? "+#,##0.00 €;-#,##0.00 €;0.00 €"
            : "+€#,##0.00;-€#,##0.00;€0.00";
}
