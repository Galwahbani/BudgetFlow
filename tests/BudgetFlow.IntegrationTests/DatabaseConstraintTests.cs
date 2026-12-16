using BudgetFlow.Domain;
using BudgetFlow.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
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

    [Theory]
    [InlineData("INSERT INTO Budgets (Month, LimitCents, CategoryId) VALUES ('2026-12-01', 100, 1)")]
    [InlineData("INSERT INTO Budgets (Month, LimitCents) VALUES ('2026-12-02', 100)")]
    [InlineData("INSERT INTO Budgets (Month, LimitCents) VALUES ('2026-13-01', 100)")]
    [InlineData("INSERT INTO Budgets (Month, LimitCents) VALUES ('2026-12-01', 1.5)")]
    [InlineData("INSERT INTO Transactions (Date, AmountCents, CategoryId) VALUES ('2026-12-01', 1.5, 1)")]
    [InlineData("UPDATE Categories SET Type = 0 WHERE Id = 5")]
    [InlineData("UPDATE Budgets SET CategoryId = 1")]
    public void Database_RejectsInvalidFinancialWrites(string sql)
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        context.Budgets.Add(new Budget(new DateOnly(2026, 11, 1), 500, context.Categories.Find(5)));
        context.SaveChanges();

        var error = Assert.Throws<SqliteException>(() => context.Database.ExecuteSqlRaw(sql));
        Assert.Equal(1811, error.SqliteExtendedErrorCode);
    }

    [Fact]
    public async Task CompetingInserts_AreReportedAndLeaveContextUsable()
    {
        using var database = new TestDatabase();
        using var first = database.CreateContext();
        using var second = database.CreateContext();
        var categories = new CategoryRepository(second);
        var budgets = new BudgetRepository(second);
        var month = new DateOnly(2026, 12, 1);
        Assert.False(await categories.ExistsNameAsync("REISE", TransactionType.Expense));
        Assert.False(await budgets.ExistsAsync(month, null));

        await new CategoryRepository(first).AddAsync(new Category("Reise", TransactionType.Expense));
        await new BudgetRepository(first).AddAsync(new Budget(month, 500));

        var categoryConflict = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            categories.AddAsync(new Category("Reise", TransactionType.Expense)));
        Assert.Equal("Diese Kategorie existiert bereits.", categoryConflict.Message);
        var budgetConflict = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            budgets.AddAsync(new Budget(month, 900)));
        Assert.Equal("Für diesen Monat existiert bereits ein solches Budget.", budgetConflict.Message);

        await budgets.AddAsync(new Budget(month.AddMonths(1), 750));
        Assert.Equal(500, (await budgets.ListAsync(month)).Single().LimitCents);
        Assert.Equal(2, second.Budgets.Count());
    }

    [Fact]
    public async Task Upgrade_PreservesExistingRecordsAndEnforcesIntegerSavings()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        await context.GetService<IMigrator>().MigrateAsync("20261210145809_AddSavingsGoals");
        await context.Database.ExecuteSqlRawAsync("""
            INSERT INTO SavingsGoals (Name, TargetCents, InitialCents, StartDate, RateCents, Frequency, Priority)
            VALUES ('Reise', 120000, 12500, '2026-02-01', 1000, 0, 1);
            INSERT INTO SavingsContributions (SavingsGoalId, Date, AmountCents)
            VALUES (1, '2026-03-01', 331);
            """);

        await context.Database.MigrateAsync();
        var goal = await context.SavingsGoals.Include(g => g.Contributions).SingleAsync();
        Assert.Equal(12831L, goal.SavedCents);
        Assert.Throws<SqliteException>(() =>
            context.Database.ExecuteSqlRaw("UPDATE SavingsGoals SET InitialCents = 1.5"));
        Assert.Throws<SqliteException>(() =>
            context.Database.ExecuteSqlRaw("UPDATE SavingsContributions SET AmountCents = 1.5"));
    }
}
