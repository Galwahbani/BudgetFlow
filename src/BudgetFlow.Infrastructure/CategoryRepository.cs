using BudgetFlow.Application;
using BudgetFlow.Domain;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BudgetFlow.Infrastructure;

/// <summary>
/// Implements category persistence and reference checks.
/// </summary>
public class CategoryRepository(BudgetFlowDbContext db)
    : ICategoryRepository
{
    public Task<Category?> GetAsync(int id)
    {
        return db.Categories.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IReadOnlyList<Category>> ListAsync()
    {
        return await db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Type)
            .ThenBy(c => c.Name)
            .ToListAsync();
    }

    public Task<bool> ExistsNameAsync(
        string nameKey, TransactionType type, int? excludeId = null)
    {
        return db.Categories.AnyAsync(c =>
            c.NameKey == nameKey &&
            c.Type == type &&
            (!excludeId.HasValue || c.Id != excludeId.Value));
    }

    public async Task<bool> IsReferencedAsync(int id)
    {
        return await db.Transactions.AnyAsync(t => t.CategoryId == id)
            || await db.Budgets.AnyAsync(b => b.CategoryId == id);
    }

    public async Task AddAsync(Category category)
    {
        db.Categories.Add(category);
        await SaveUniqueAsync(category);
    }

    public async Task UpdateAsync(Category category)
    {
        db.Categories.Update(category);
        await SaveUniqueAsync(category);
    }

    public async Task DeleteAsync(Category category)
    {
        db.Categories.Remove(category);
        await db.SaveChangesAsync();
    }

    private async Task SaveUniqueAsync(Category category)
    {
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (
            ex.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
        {
            // A second request may have committed between the pre-check and this write.
            db.Entry(category).State = EntityState.Detached;
            throw new InvalidOperationException("Diese Kategorie existiert bereits.", ex);
        }
    }
}
