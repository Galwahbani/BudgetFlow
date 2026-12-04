using BudgetFlow.Domain;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BudgetFlow.IntegrationTests;

public class DatabaseTests
{
    private static readonly DateOnly Month =
        new(2026, 12, 1);

    [Fact]
    public void Migration_CreatesDatabaseAndPredefinedCategories()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        Assert.NotEmpty(
            context.Database.GetAppliedMigrations());

        Assert.Empty(
            context.Database.GetPendingMigrations());

        var categories = context.Categories
            .OrderBy(c => c.Id)
            .ToList();

        Assert.Equal(9, categories.Count);

        Assert.All(categories,
            category => Assert.True(category.IsPredefined));

        Assert.Equal(3, categories.Count(
            c => c.Type == TransactionType.Income));

        Assert.Equal(6, categories.Count(
            c => c.Type == TransactionType.Expense));

        Assert.Equal(
            new[]
            {
                "Gehalt",
                "Sozialleistungen",
                "Sonstige Einnahmen",
                "Wohnen",
                "Lebensmittel",
                "Mobilität",
                "Gesundheit",
                "Freizeit",
                "Sonstige Ausgaben"
            },
            categories.Select(c => c.Name).ToArray());
    }

    [Fact]
    public void SaveChanges_PersistsTransactionsAndBudgets()
    {
        using var database = new TestDatabase();

        using (var context = database.CreateContext())
        {
            var category = context.Categories.Single(
                c => c.Name == "Lebensmittel");

            context.Transactions.Add(
                new Transaction(
                    12345,
                    Month,
                    category,
                    "Testausgabe"));

            context.Budgets.Add(
                new Budget(Month, 50000, category));

            context.SaveChanges();
        }

        // Reopen the database using a different DbContext.
        using var verification = database.CreateContext();

        var transaction = verification.Transactions
            .Include(t => t.Category)
            .Single();

        var budget = verification.Budgets
            .Include(b => b.Category)
            .Single();

        Assert.True(transaction.Id > 0);
        Assert.Equal(12345L, transaction.AmountCents);
        Assert.Equal(Month, transaction.Date);
        Assert.Equal("Testausgabe", transaction.Description);
        Assert.Equal("Lebensmittel", transaction.Category.Name);
        Assert.Equal(TransactionType.Expense, transaction.Type);

        Assert.True(budget.Id > 0);
        Assert.Equal(50000L, budget.LimitCents);
        Assert.Equal(Month, budget.Month);
        Assert.Equal(transaction.CategoryId, budget.CategoryId);
    }

    [Fact]
    public void SaveChanges_DuplicateCategory_IsRejected()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        context.Categories.Add(
            new Category(
                "  gehalt  ",
                TransactionType.Income));

        var exception = Assert.Throws<DbUpdateException>(
            () => context.SaveChanges());

        var sqliteException = Assert.IsType<SqliteException>(
            exception.InnerException);

        Assert.Equal(19, sqliteException.SqliteErrorCode);

        using var verification = database.CreateContext();

        Assert.Equal(9, verification.Categories.Count());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SaveChanges_DuplicateMonthlyBudget_IsRejected(
        bool categorySpecific)
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        Category? category = categorySpecific
            ? context.Categories.Single(
                c => c.Name == "Lebensmittel")
            : null;

        context.Budgets.Add(
            new Budget(Month, 50000, category));

        context.SaveChanges();

        context.Budgets.Add(
            new Budget(Month, 75000, category));

        var exception = Assert.Throws<DbUpdateException>(
            () => context.SaveChanges());

        var sqliteException = Assert.IsType<SqliteException>(
            exception.InnerException);

        Assert.Equal(19, sqliteException.SqliteErrorCode);

        using var verification = database.CreateContext();

        Assert.Single(verification.Budgets);

        Assert.Equal(
            50000L,
            verification.Budgets.Single().LimitCents);
    }

    [Fact]
    public void SaveChanges_DeleteReferencedCategory_IsRejected()
    {
        using var database = new TestDatabase();

        int categoryId;

        using (var context = database.CreateContext())
        {
            var category = new Category(
                "Testkategorie",
                TransactionType.Expense);

            context.Categories.Add(category);
            context.SaveChanges();

            categoryId = category.Id;

            context.Transactions.Add(
                new Transaction(5000, Month, category));

            context.SaveChanges();
        }

        using (var context = database.CreateContext())
        {
            var category = context.Categories.Single(
                c => c.Id == categoryId);

            context.Categories.Remove(category);

            var exception = Assert.Throws<DbUpdateException>(
                () => context.SaveChanges());

            var sqliteException = Assert.IsType<SqliteException>(
                exception.InnerException);

            Assert.Equal(19, sqliteException.SqliteErrorCode);
        }

        using var verification = database.CreateContext();

        Assert.True(verification.Categories.Any(
            c => c.Id == categoryId));

        Assert.True(verification.Transactions.Any(
            t => t.CategoryId == categoryId));
    }
}