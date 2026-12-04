using BudgetFlow.Domain;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BudgetFlow.IntegrationTests;

public class DatabaseConstraintTests
{
    [Fact]
    public void Database_RejectsZeroTransactionAmount()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        var category = context.Categories.Single(
            c => c.Name == "Lebensmittel");

        var transaction = new Transaction(
            5000,
            new DateOnly(2026, 12, 1),
            category);

        context.Transactions.Add(transaction);
        context.SaveChanges();

        var exception = Assert.Throws<SqliteException>(() =>
            context.Database.ExecuteSqlInterpolated(
                $"UPDATE Transactions SET AmountCents = 0 WHERE Id = {transaction.Id}"));

        Assert.Equal(19, exception.SqliteErrorCode);

        using var verification = database.CreateContext();

        Assert.Equal(
            5000L,
            verification.Transactions.Single().AmountCents);
    }

    [Fact]
    public void Database_RejectsNegativeBudgetLimit()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        var budget = new Budget(
            new DateOnly(2026, 12, 1),
            50000);

        context.Budgets.Add(budget);
        context.SaveChanges();

        var exception = Assert.Throws<SqliteException>(() =>
            context.Database.ExecuteSqlInterpolated(
                $"UPDATE Budgets SET LimitCents = -100 WHERE Id = {budget.Id}"));

        Assert.Equal(19, exception.SqliteErrorCode);

        using var verification = database.CreateContext();

        Assert.Equal(
            50000L,
            verification.Budgets.Single().LimitCents);
    }
}