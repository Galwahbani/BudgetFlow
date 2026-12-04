using BudgetFlow.Domain;
using Xunit;

namespace BudgetFlow.UnitTests;

public class TransactionTests
{
    [Fact]
    public void Constructor_ValidIncome_CreatesTransaction()
    {
        var category = new Category(
            "Gehalt", TransactionType.Income);

        var date = new DateOnly(2026, 12, 1);

        var transaction = new Transaction(
            250000, date, category, " Monatsgehalt ");

        Assert.Equal(250000L, transaction.AmountCents);
        Assert.Equal(date, transaction.Date);
        Assert.Equal(TransactionType.Income, transaction.Type);
        Assert.Same(category, transaction.Category);
        Assert.Equal("Monatsgehalt", transaction.Description);
    }

    [Fact]
    public void Constructor_ValidExpense_CreatesTransaction()
    {
        var category = new Category(
            "Lebensmittel", TransactionType.Expense);

        var transaction = new Transaction(
            5000,
            new DateOnly(2026, 12, 4),
            category);

        Assert.Equal(5000L, transaction.AmountCents);
        Assert.Equal(TransactionType.Expense, transaction.Type);
        Assert.Null(transaction.Description);
    }

    [Theory]
    [InlineData(0L)]
    [InlineData(-100L)]
    public void Constructor_InvalidAmount_ThrowsArgumentException(
        long amount)
    {
        var category = new Category(
            "Gehalt", TransactionType.Income);

        Assert.Throws<ArgumentException>(() =>
            new Transaction(
                amount,
                new DateOnly(2026, 12, 1),
                category));
    }

    [Fact]
    public void Update_ValidValues_ChangesTransaction()
    {
        var originalCategory = new Category(
            "Lebensmittel", TransactionType.Expense);

        var newCategory = new Category(
            "Freizeit", TransactionType.Expense);

        var transaction = new Transaction(
            5000,
            new DateOnly(2026, 12, 1),
            originalCategory);

        var newDate = new DateOnly(2026, 12, 4);

        transaction.Update(
            7500,
            newDate,
            newCategory,
            "Kino");

        Assert.Equal(7500L, transaction.AmountCents);
        Assert.Equal(newDate, transaction.Date);
        Assert.Same(newCategory, transaction.Category);
        Assert.Equal("Kino", transaction.Description);
        Assert.Equal(TransactionType.Expense, transaction.Type);
    }

    [Fact]
    public void Update_ChangingType_IsRejected()
    {
        var incomeCategory = new Category(
            "Gehalt", TransactionType.Income);

        var expenseCategory = new Category(
            "Wohnen", TransactionType.Expense);

        var date = new DateOnly(2026, 12, 1);

        var transaction = new Transaction(
            250000, date, incomeCategory);

        Assert.Throws<InvalidOperationException>(() =>
            transaction.Update(
                100000, date, expenseCategory));

        Assert.Equal(TransactionType.Income, transaction.Type);
        Assert.Equal(250000L, transaction.AmountCents);
        Assert.Same(incomeCategory, transaction.Category);
    }

    [Fact]
    public void Update_InvalidAmount_PreservesOriginalValues()
    {
        var category = new Category(
            "Wohnen", TransactionType.Expense);

        var date = new DateOnly(2026, 12, 1);

        var transaction = new Transaction(
            100000, date, category);

        Assert.Throws<ArgumentException>(() =>
            transaction.Update(
                -100,
                new DateOnly(2026, 12, 4),
                category));

        Assert.Equal(100000L, transaction.AmountCents);
        Assert.Equal(date, transaction.Date);
    }

    [Fact]
    public void Constructor_WhitespaceDescription_StoresNull()
    {
        var category = new Category(
            "Wohnen", TransactionType.Expense);

        var transaction = new Transaction(
            100000,
            new DateOnly(2026, 12, 1),
            category,
            "   ");

        Assert.Null(transaction.Description);
    }
}