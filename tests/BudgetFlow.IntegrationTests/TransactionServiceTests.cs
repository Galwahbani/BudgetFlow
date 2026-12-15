using BudgetFlow.Application;
using BudgetFlow.Infrastructure;
using Xunit;

namespace BudgetFlow.IntegrationTests;

public class TransactionServiceTests
{
    private static readonly DateOnly Month =
        new(2026, 12, 1);

    [Fact]
    public async Task RecentForDashboard_ReturnsLastThreeInsertionsAcrossMonths()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        var service = new TransactionService(
            new TransactionRepository(context), new CategoryRepository(context));

        var first = await service.CreateAsync(new TransactionInput(1m, Month, 5, 1));
        var second = await service.CreateAsync(new TransactionInput(2m, Month, 1, 0));
        var third = await service.CreateAsync(new TransactionInput(3m, Month, 5, 1));
        var fourth = await service.CreateAsync(
            new TransactionInput(4.25m, Month.AddMonths(-1), 5, 1, "Markt"));
        await service.UpdateAsync(first.Id, new TransactionInput(9m, Month.AddDays(1), 5, 1));
        context.ChangeTracker.Clear();

        var recent = await service.GetRecentForDashboardAsync();
        Assert.Equal(new[] { fourth, third, second }, recent);
        var byDate = await service.ListAsync(new TransactionQuery());
        Assert.Equal(first.Id, byDate[0].Id);
        Assert.Equal(fourth.Id, byDate[^1].Id);
    }

    [Fact]
    public async Task RecentForDashboard_HandlesEmptyAndPartialListsAfterDeletion()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        var service = new TransactionService(
            new TransactionRepository(context), new CategoryRepository(context));

        Assert.Empty(await service.GetRecentForDashboardAsync());
        var kept = await service.CreateAsync(new TransactionInput(10m, Month, 1, 0));
        var deleted = await service.CreateAsync(new TransactionInput(1m, Month, 5, 1));
        await service.DeleteAsync(deleted.Id);
        Assert.Equal(kept, Assert.Single(await service.GetRecentForDashboardAsync()));
    }

    [Fact]
    public async Task TransactionLifecycle_CreateUpdateDelete_Works()
    {
        using var database = new TestDatabase();

        int transactionId;

        using (var context = database.CreateContext())
        {
            var service = new TransactionService(
                new TransactionRepository(context),
                new CategoryRepository(context));

            var created = await service.CreateAsync(
                new TransactionInput(
                    50m, Month, 5, 1, "Lebensmittel"));

            transactionId = created.Id;

            Assert.True(created.Id > 0);
            Assert.Equal(50m, created.Amount);
            Assert.Equal("Lebensmittel", created.CategoryName);
        }

        using (var context = database.CreateContext())
        {
            var service = new TransactionService(
                new TransactionRepository(context),
                new CategoryRepository(context));

            var stored = await service.GetAsync(transactionId);

            Assert.NotNull(stored);
            Assert.Equal(50m, stored.Amount);

            await service.UpdateAsync(
                transactionId,
                new TransactionInput(
                    75.50m,
                    new DateOnly(2026, 12, 4),
                    8,
                    1,
                    "Freizeit"));
        }

        using (var context = database.CreateContext())
        {
            var service = new TransactionService(
                new TransactionRepository(context),
                new CategoryRepository(context));

            var updated = await service.GetAsync(transactionId);

            Assert.NotNull(updated);
            Assert.Equal(75.50m, updated.Amount);
            Assert.Equal("Freizeit", updated.CategoryName);
            Assert.Equal("Freizeit", updated.Description);
            Assert.Equal(new DateOnly(2026, 12, 4),
                updated.Date);

            await service.DeleteAsync(transactionId);
        }

        using var verification = database.CreateContext();

        Assert.Empty(verification.Transactions);
    }

    [Fact]
    public async Task ListAsync_CombinedFilters_ReturnsMatchingTransactions()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        var service = new TransactionService(
            new TransactionRepository(context),
            new CategoryRepository(context));

        await service.CreateAsync(
            new TransactionInput(
                50m, Month, 5, 1, "Passend"));

        await service.CreateAsync(
            new TransactionInput(
                75m, new DateOnly(2026, 12, 31),
                5, 1, "Monatsende"));

        await service.CreateAsync(
            new TransactionInput(
                100m, Month, 4, 1, "Andere Kategorie"));

        await service.CreateAsync(
            new TransactionInput(
                2500m, Month, 1, 0, "Einnahme"));

        await service.CreateAsync(
            new TransactionInput(
                40m, new DateOnly(2026, 11, 30),
                5, 1, "Vorheriger Monat"));

        var results = await service.ListAsync(
            new TransactionQuery(
                Month,
                new DateOnly(2026, 12, 31),
                1,
                5));

        Assert.Equal(2, results.Count);

        Assert.All(results, transaction =>
        {
            Assert.Equal(5, transaction.CategoryId);
            Assert.Equal(1, transaction.Type);
            Assert.Equal(12, transaction.Date.Month);
        });

        Assert.Equal(125m, results.Sum(t => t.Amount));

        var incomeResults = await service.ListAsync(
            new TransactionQuery(Type: 0));

        Assert.Single(incomeResults);
        Assert.Equal(2500m, incomeResults[0].Amount);
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(5, 0)]
    public async Task CreateAsync_CategoryTypeMismatch_IsRejected(
        int categoryId, int type)
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        var service = new TransactionService(
            new TransactionRepository(context),
            new CategoryRepository(context));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync(
                new TransactionInput(
                    100m, Month, categoryId, type)));

        Assert.Empty(context.Transactions);
    }

    [Fact]
    public async Task ListAsync_InvalidDateRange_IsRejected()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        var service = new TransactionService(
            new TransactionRepository(context),
            new CategoryRepository(context));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.ListAsync(
                new TransactionQuery(
                    new DateOnly(2026, 12, 31),
                    Month)));
    }
}
