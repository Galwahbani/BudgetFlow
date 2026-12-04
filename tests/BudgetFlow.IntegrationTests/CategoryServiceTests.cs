using BudgetFlow.Application;
using BudgetFlow.Domain;
using BudgetFlow.Infrastructure;
using Xunit;

namespace BudgetFlow.IntegrationTests;

public class CategoryServiceTests
{
    [Fact]
    public async Task CustomCategory_CreateRenameDelete_Works()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        var service = new CategoryService(
            new CategoryRepository(context));

        await service.CreateAsync("  Studium  ", 1);

        var categories = await service.ListAsync();

        var created = categories.Single(
            c => c.Name == "Studium");

        Assert.False(created.IsPredefined);
        Assert.Equal(1, created.Type);

        await service.RenameAsync(
            created.Id, "Weiterbildung");

        using (var verification = database.CreateContext())
        {
            var renamed = verification.Categories.Single(
                c => c.Id == created.Id);

            Assert.Equal("Weiterbildung", renamed.Name);
            Assert.Equal("WEITERBILDUNG", renamed.NameKey);
        }

        await service.DeleteAsync(created.Id);

        using var finalVerification =
            database.CreateContext();

        Assert.False(finalVerification.Categories.Any(
            c => c.Id == created.Id));

        Assert.Equal(9,
            finalVerification.Categories.Count());
    }

    [Fact]
    public async Task CreateAsync_DuplicateNameWithinSameType_IsRejected()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        var service = new CategoryService(
            new CategoryRepository(context));

        await service.CreateAsync("Testkategorie", 1);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateAsync(
                "  testkategorie  ", 1));

        // The same name is allowed for another type.
        await service.CreateAsync("Testkategorie", 0);

        var categories = await service.ListAsync();

        Assert.Equal(2, categories.Count(
            c => c.Name == "Testkategorie"));
    }

    [Fact]
    public async Task PredefinedCategory_RenameAndDelete_AreRejected()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        var service = new CategoryService(
            new CategoryRepository(context));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.RenameAsync(1, "Neues Gehalt"));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.DeleteAsync(1));

        using var verification = database.CreateContext();

        var category = verification.Categories.Single(
            c => c.Id == 1);

        Assert.Equal("Gehalt", category.Name);
        Assert.True(category.IsPredefined);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DeleteAsync_ReferencedCategory_IsRejected(
        bool referencedByBudget)
    {
        using var database = new TestDatabase();

        int categoryId;

        using (var context = database.CreateContext())
        {
            var category = new Category(
                "Testkategorie",
                TransactionType.Expense);

            context.Categories.Add(category);

            await context.SaveChangesAsync();

            categoryId = category.Id;

            var month = new DateOnly(2026, 12, 1);

            if (referencedByBudget)
            {
                context.Budgets.Add(
                    new Budget(month, 50000, category));
            }
            else
            {
                context.Transactions.Add(
                    new Transaction(5000, month, category));
            }

            await context.SaveChangesAsync();
        }

        using (var context = database.CreateContext())
        {
            var service = new CategoryService(
                new CategoryRepository(context));

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.DeleteAsync(categoryId));
        }

        using var verification = database.CreateContext();

        Assert.True(verification.Categories.Any(
            c => c.Id == categoryId));
    }
}