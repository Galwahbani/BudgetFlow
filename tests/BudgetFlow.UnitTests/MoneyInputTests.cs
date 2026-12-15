using BudgetFlow.Domain;
using Xunit;

namespace BudgetFlow.UnitTests;

public class MoneyInputTests
{
    [Theory]
    [InlineData("12.50", 1250L)]
    [InlineData("12,50", 1250L)]
    [InlineData("12", 1200L)]
    [InlineData("12.5", 1250L)]
    [InlineData("0.01", 1L)]
    [InlineData("1250", 125000L)]
    [InlineData(" 12,50 ", 1250L)]
    [InlineData("١٢٫٥٠", 1250L)]
    [InlineData("۱۲٫۵۰", 1250L)]
    [InlineData("92233720368547758.07", long.MaxValue)]
    public void TryParse_ValidInput_ReturnsCorrectAmount(
        string input, long expectedCents)
    {
        Assert.True(MoneyInput.TryParse(
            input, false, out var amount));

        Assert.Equal(expectedCents, Money.ToCents(amount));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("abc")]
    [InlineData("-12.50")]
    [InlineData("+12.50")]
    [InlineData("12.555")]
    [InlineData("12,555")]
    [InlineData("1.234")]
    [InlineData("1,234.56")]
    [InlineData("1.234,56")]
    [InlineData("١٬٢٣٤٫٥٦")]
    [InlineData("1e3")]
    [InlineData("12..50")]
    [InlineData("12,")]
    [InlineData(".50")]
    [InlineData("12 50")]
    [InlineData("92233720368547758.08")]
    public void TryParse_InvalidInput_IsRejected(string? input)
    {
        Assert.False(MoneyInput.TryParse(
            input, false, out _));

        Assert.False(MoneyInput.TryParse(
            input, true, out _));
    }

    [Theory]
    [InlineData("0")]
    [InlineData("0.00")]
    [InlineData("0,00")]
    [InlineData("٠٫٠٠")]
    public void TryParse_Zero_RespectsFieldPolicy(string input)
    {
        Assert.False(MoneyInput.TryParse(
            input, false, out _));

        Assert.True(MoneyInput.TryParse(
            input, true, out var amount));

        Assert.Equal(0m, amount);
    }
}
