using BudgetFlow.Application;

namespace BudgetFlow.UnitTests;

public class BudgetUtilizationTests
{
    [Theory]
    [InlineData(0L, 1, "0.0", false)]
    [InlineData(1L, 3, "0.001", false)]
    [InlineData(12345L, 1, "12.3", false)]
    [InlineData(79999L, 3, "79.999", false)]
    [InlineData(80000L, 1, "80.0", true)]
    [InlineData(80001L, 3, "80.001", true)]
    [InlineData(99999L, 3, "99.999", true)]
    [InlineData(100000L, 1, "100.0", false)]
    [InlineData(100001L, 3, "100.001", false)]
    [InlineData(110000L, 1, "110.0", false)]
    public void PercentagePreservesThresholds(long cents, int digits, string text, bool near)
    {
        var budget = Status(1000m, cents / 100m);

        Assert.Equal(digits, budget.UtilizationDecimals);
        Assert.Equal(text, budget.UtilizationPercent.ToString(
            $"N{digits}", System.Globalization.CultureInfo.InvariantCulture));
        Assert.Equal(Math.Min(100m, cents / 1000m), budget.ProgressPercent);
        Assert.Equal(near, budget.IsNearLimit);
        Assert.Equal(cents == 100000L, budget.IsAtLimit);
        Assert.Equal(cents > 100000L, budget.IsExceeded);
    }

    [Theory]
    [InlineData(99999999L, "99.999999")]
    [InlineData(100000001L, "100.000001")]
    public void MaximumLimitRetainsOneCent(long cents, string text)
    {
        var budget = Status(1_000_000m, cents / 100m);

        Assert.Equal(6, budget.UtilizationDecimals);
        Assert.Equal(text, budget.UtilizationPercent.ToString(
            $"N{budget.UtilizationDecimals}", System.Globalization.CultureInfo.InvariantCulture));
    }

    private static BudgetStatusDto Status(decimal limit, decimal actual) =>
        new(1, new DateOnly(2026, 12, 1), null, null, limit, actual,
            limit - actual, actual > limit);
}
