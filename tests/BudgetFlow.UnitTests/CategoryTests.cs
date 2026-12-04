using BudgetFlow.Domain;
using Xunit;

namespace BudgetFlow.UnitTests;

public class CategoryTests
{
    [Fact]
    public void Constructor_ValidName_NormalizesName()
    {
        var category = new Category(
            "  Lebensmittel  ",
            TransactionType.Expense);

        Assert.Equal("Lebensmittel", category.Name);
        Assert.Equal("LEBENSMITTEL", category.NameKey);
        Assert.Equal(TransactionType.Expense, category.Type);
        Assert.False(category.IsPredefined);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyName_ThrowsArgumentException(
        string name)
    {
        Assert.Throws<ArgumentException>(() =>
            new Category(name, TransactionType.Expense));
    }

    [Fact]
    public void Constructor_InvalidType_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Category("Test", (TransactionType)99));
    }

    [Fact]
    public void Rename_CustomCategory_UpdatesNameAndKey()
    {
        var category = new Category(
            "Freizeit", TransactionType.Expense);

        category.Rename("  Unterhaltung  ");

        Assert.Equal("Unterhaltung", category.Name);
        Assert.Equal("UNTERHALTUNG", category.NameKey);
    }

    [Fact]
    public void Rename_PredefinedCategory_IsRejected()
    {
        var category = new Category(
            "Gehalt",
            TransactionType.Income,
            isPredefined: true);

        Assert.Throws<InvalidOperationException>(() =>
            category.Rename("Neuer Name"));

        Assert.Equal("Gehalt", category.Name);
        Assert.True(category.IsPredefined);
    }

    [Fact]
    public void Rename_InvalidName_PreservesOriginalName()
    {
        var category = new Category(
            "Freizeit", TransactionType.Expense);

        Assert.Throws<ArgumentException>(() =>
            category.Rename("   "));

        Assert.Equal("Freizeit", category.Name);
        Assert.Equal("FREIZEIT", category.NameKey);
    }
}