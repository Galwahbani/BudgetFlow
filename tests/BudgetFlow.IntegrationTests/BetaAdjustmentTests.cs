using BudgetFlow.Application;
using BudgetFlow.Domain;
using BudgetFlow.Infrastructure;
using Xunit;

namespace BudgetFlow.IntegrationTests;

public class BetaAdjustmentTests
{
    private static readonly DateOnly Today = new(2026, 12, 15);

    [Theory]
    [InlineData("Salary", 0)]
    [InlineData("Social benefits", 0)]
    [InlineData("Other income", 0)]
    [InlineData("Housing", 1)]
    [InlineData("Groceries", 1)]
    [InlineData("Transport", 1)]
    [InlineData("Health", 1)]
    [InlineData("Leisure", 1)]
    [InlineData("Other expenses", 1)]
    [InlineData("الراتب", 0)]
    [InlineData("المساعدات الاجتماعية", 0)]
    [InlineData("إيرادات أخرى", 0)]
    [InlineData("السكن", 1)]
    [InlineData("المواد الغذائية", 1)]
    [InlineData("المواصلات", 1)]
    [InlineData("الصحة", 1)]
    [InlineData("الترفيه", 1)]
    [InlineData("مصروفات أخرى", 1)]
    public async Task LocalizedPredefinedNameCannotBeCreatedOrRenamed(string name, int type)
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        var service = new CategoryService(new CategoryRepository(context));
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateAsync("  " + name.ToUpperInvariant() + "  ", type));
        await service.CreateAsync("Beta unique test category", type);
        var created = (await service.ListAsync()).Single(c => c.Name == "Beta unique test category");
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.RenameAsync(created.Id, name));
        Assert.Equal("Beta unique test category", (await service.ListAsync()).Single(c => c.Id == created.Id).Name);
    }

    [Fact]
    public async Task EntryLimitAppliesToTransactionsAndBudgetsOnCreateAndUpdate()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        var categories = new CategoryRepository(context);
        var transactions = new TransactionService(new TransactionRepository(context), categories);
        var budgets = new BudgetService(new BudgetRepository(context), new TransactionRepository(context), categories);
        var month = new DateOnly(Today.Year, Today.Month, 1);
        const decimal limit = 1000000m;
        await Assert.ThrowsAsync<ArgumentException>(() => transactions.CreateAsync(new TransactionInput(limit + 0.01m, Today, 1, 0)));
        var transaction = await transactions.CreateAsync(new TransactionInput(limit, Today, 1, 0));
        await Assert.ThrowsAsync<ArgumentException>(() => transactions.UpdateAsync(transaction.Id, new TransactionInput(limit + 0.01m, Today, 1, 0)));
        Assert.Equal(limit, (await transactions.GetAsync(transaction.Id))!.Amount);
        await Assert.ThrowsAsync<ArgumentException>(() => budgets.CreateAsync(new BudgetInput(month, limit + 0.01m)));
        await budgets.CreateAsync(new BudgetInput(month, limit));
        var budget = Assert.Single(await budgets.ListAsync(month));
        await Assert.ThrowsAsync<ArgumentException>(() => budgets.UpdateLimitAsync(budget.Id, limit + 0.01m));
        Assert.Equal(limit, Assert.Single(await budgets.ListAsync(month)).Limit);
    }

    [Fact]
    public async Task SavingsLimitAndOverfundingPreserveActualAmounts()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        var service = new SavingsGoalService(new SavingsGoalRepository(context), new ForecastService(new TransactionRepository(context)));
        SavingsGoalInput Input(decimal target, decimal initial, decimal rate) => new("Test", target, initial, null, rate, SavingsFrequency.Monthly, 1);
        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(Input(1000000.01m, 0, 0), Today));
        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(Input(100, 1000000.01m, 0), Today));
        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(Input(100, 0, 1000000.01m), Today));
        await service.CreateAsync(Input(100, 80, 20), Today);
        var goal = Assert.Single((await service.GetPlanAsync(Today, 200m)).Goals);
        await Assert.ThrowsAsync<ArgumentException>(() => service.UpdateAsync(goal.Id, Input(1000000.01m, 80, 20)));
        await Assert.ThrowsAsync<ArgumentException>(() => service.AddContributionAsync(goal.Id, 1000000.01m, Today, Today));
        await service.AddContributionAsync(goal.Id, 50m, Today, Today);
        goal = Assert.Single((await service.GetPlanAsync(Today, 200m)).Goals);
        Assert.Equal(130m, goal.Saved);
        Assert.Equal(0m, goal.Remaining);
        Assert.True(goal.IsCompleted);
        Assert.Equal(0m, goal.Allocation);
        await Assert.ThrowsAsync<ArgumentException>(() => service.UpdateContributionAsync(goal.Id, goal.Contributions.Single().Id, 1000000.01m, Today, Today));
        Assert.Equal(130m, Assert.Single((await service.GetPlanAsync(Today, 200m)).Goals).Saved);
        await Assert.ThrowsAsync<ArgumentException>(() => service.GetPlanAsync(Today, 1000000.01m));
    }
}
