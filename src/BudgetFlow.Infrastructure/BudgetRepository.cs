using BudgetFlow.Application;
using BudgetFlow.Domain;
using Microsoft.EntityFrameworkCore;

namespace BudgetFlow.Infrastructure;

/// <summary>
/// Implements persistence for monthly budgets.
/// </summary>
public class BudgetRepository(BudgetFlowDbContext db)
    : IBudgetRepository
{
    public Task<Budget?> GetAsync(int id)
    {
        return db.Budgets
            .Include(b => b.Category)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<IReadOnlyList<Budget>> ListAsync(DateOnly month)
    {
        return await db.Budgets
            .Include(b => b.Category)
            .AsNoTracking()
            .Where(b => b.Month == month)
            .OrderBy(b => b.CategoryId)
            .ToListAsync();
    }

    public Task<bool> ExistsAsync(DateOnly month, int? categoryId)
    {
        return db.Budgets.AnyAsync(b =>
            b.Month == month && b.CategoryId == categoryId);
    }

    public async Task AddAsync(Budget budget)
    {
        db.Budgets.Add(budget);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Budget budget)
    {
        db.Budgets.Update(budget);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Budget budget)
    {
        db.Budgets.Remove(budget);
        await db.SaveChangesAsync();
    }
}
