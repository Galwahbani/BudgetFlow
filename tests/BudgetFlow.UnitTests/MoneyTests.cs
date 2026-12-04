using BudgetFlow.Domain;
using Xunit;

namespace BudgetFlow.UnitTests;

public class MoneyTests
{
    [Fact]
    public void ToCents_ValidAmount_ReturnsCorrectCents()
    {
        Assert.Equal(12345L, Money.ToCents(123.45m));
        Assert.Equal(1L, Money.ToCents(0.01m));
        Assert.Equal(100L, Money.ToCents(1m));
    }

    [Fact]
    public void ToEuros_ValidCents_ReturnsCorrectAmount()
    {
        Assert.Equal(123.45m, Money.ToEuros(12345));
        Assert.Equal(0.01m, Money.ToEuros(1));
        Assert.Equal(0m, Money.ToEuros(0));
    }

    [Fact]
    public void ToCents_ZeroAmount_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => Money.ToCents(0m));
    }

    [Fact]
    public void ToCents_NegativeAmount_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => Money.ToCents(-10m));
    }

    [Fact]
    public void ToCents_ExcessiveDecimalPlaces_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => Money.ToCents(10.123m));
    }

    [Fact]
    public void ToCents_AmountTooLarge_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => Money.ToCents(decimal.MaxValue));
    }

    [Theory]
    [InlineData(0L)]
    [InlineData(-1L)]
    [InlineData(-100L)]
    public void ValidatePositive_InvalidCents_ThrowsArgumentException(
        long cents)
    {
        Assert.Throws<ArgumentException>(
            () => Money.ValidatePositive(cents));
    }

    [Fact]
    public void ValidatePositive_PositiveCents_DoesNotThrow()
    {
        var exception = Record.Exception(
            () => Money.ValidatePositive(1));

        Assert.Null(exception);
    }
}