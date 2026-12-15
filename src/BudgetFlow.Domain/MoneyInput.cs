using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace BudgetFlow.Domain;

/// <summary>
/// Parses ungrouped monetary input with at most two decimal places.
/// Supports German, English and Arabic decimal notation.
/// </summary>
public static class MoneyInput
{
    public static bool TryParse(
        string? raw, bool allowZero, out decimal amount)
    {
        amount = 0m;

        if (string.IsNullOrWhiteSpace(raw))
            return false;

        var normalized = new StringBuilder();

        foreach (char c in raw.Trim())
        {
            normalized.Append(c switch
            {
                >= '\u0660' and <= '\u0669'
                    => (char)('0' + c - '\u0660'),

                >= '\u06F0' and <= '\u06F9'
                    => (char)('0' + c - '\u06F0'),

                ',' or '\u066B' => '.',

                _ => c
            });
        }

        string value = normalized.ToString();

        if (!Regex.IsMatch(
                value, @"\A[0-9]+(\.[0-9]{1,2})?\z"))
            return false;

        if (!decimal.TryParse(
                value,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out var parsed))
            return false;

        if (parsed > long.MaxValue / 100m ||
            parsed < 0m ||
            (!allowZero && parsed == 0m))
            return false;

        amount = parsed;
        return true;
    }
}
