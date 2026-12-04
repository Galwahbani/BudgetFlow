using BudgetFlow.Application;
using BudgetFlow.Infrastructure;
using Xunit;

namespace BudgetFlow.IntegrationTests;

public class BudgetServiceTests
{
    private static readonly DateOnly Month =
        new(2026, 12, 1);

    [Fact]
    public async Task BudgetLifecycle_AndStatusCalculations_Work()
    {
        using var database = new TestDatabase();

        using (var context = database.CreateContext())
        {
            var transactions = new TransactionService(
                new TransactionRepository(context),
                new CategoryRepository(context));

            var budgets = new BudgetService(
                new BudgetRepository(context),
                new TransactionRepository(context),
                new CategoryRepository(context));

            await budgets.CreateAsync(
                new BudgetInput(Month, 1500m));

            await budgets.CreateAsync(
                new BudgetInput(Month, 500m, 5));

            await transactions.CreateAsync(
                new TransactionInput(
                    600m, Month, 5, 1));

            await transactions.CreateAsync(
                new TransactionInput(
                    800m, Month, 4, 1));

            await transactions.CreateAsync(
                new TransactionInput(
                    2500m, Month, 1, 0));
        }

        using (var context = database.CreateContext())
        {
            var service = new BudgetService(
                new BudgetRepository(context),
                new TransactionRepository(context),
                new CategoryRepository(context));

            var statuses = await service.GetStatusAsync(Month);

            Assert.Equal(2, statuses.Count);

            var overall = statuses.Single(
                b => b.CategoryId == null);

            var category = statuses.Single(
                b => b.CategoryId == 5);

            Assert.Equal(1500m, overall.Limit);
            Assert.Equal(1400m, overall.ActualExpenses);
            Assert.Equal(100m, overall.Remaining);
            Assert.False(overall.IsExceeded);

            Assert.Equal(500m, category.Limit);
            Assert.Equal(600m, category.ActualExpenses);
            Assert.Equal(-100m, category.Remaining);
            Assert.True(category.IsExceeded);

            var budgets = await service.ListAsync(Month);

            var foodBudget = budgets.Single(
                b => b.CategoryId == 5);

            await service.UpdateLimitAsync(
                foodBudget.Id, 700m);
        }

        using (var context = database.CreateContext())
        {
            var service = new BudgetService(
                new BudgetRepository(context),
                new TransactionRepository(context),
                new CategoryRepository(context));

            var statuses = await service.GetStatusAsync(Month);

            var category = statuses.Single(
                b => b.CategoryId == 5);

            Assert.Equal(700m, category.Limit);
            Assert.Equal(100m, category.Remaining);
            Assert.False(category.IsExceeded);

            var budgets = await service.ListAsync(Month);

            var overall = budgets.Single(
                b => b.CategoryId == null);

            await service.DeleteAsync(overall.Id);
        }

        using var verification = database.CreateContext();

        var remaining = Assert.Single(verification.Budgets);

        Assert.Equal(5, remaining.CategoryId);
        Assert.Equal(70000L, remaining.LimitCents);
        Assert.Equal(3, verification.Transactions.Count());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task CreateAsync_DuplicateMonthlyBudget_IsRejected(
        bool categorySpecific)
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        var service = new BudgetService(
            new BudgetRepository(context),
            new TransactionRepository(context),
            new CategoryRepository(context));

        int? categoryId = categorySpecific ? 5 : null;

        await service.CreateAsync(
            new BudgetInput(Month, 500m, categoryId));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateAsync(
                new BudgetInput(Month, 750m, categoryId)));

        using var verification = database.CreateContext();

        Assert.Single(verification.Budgets);

        Assert.Equal(
            50000L,
            verification.Budgets.Single().LimitCents);
    }

    [Fact]
    public async Task CreateAsync_IncomeCategory_IsRejected()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        var service = new BudgetService(
            new BudgetRepository(context),
            new TransactionRepository(context),
            new CategoryRepository(context));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync(
                new BudgetInput(Month, 500m, 1)));

        Assert.Empty(context.Budgets);
    }
}