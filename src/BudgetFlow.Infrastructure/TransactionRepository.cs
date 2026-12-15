using BudgetFlow.Application;
using BudgetFlow.Domain;
using Microsoft.EntityFrameworkCore;

namespace BudgetFlow.Infrastructure;

/// <summary>
/// Implements transaction persistence using EF Core.
/// </summary>
public class TransactionRepository(BudgetFlowDbContext db)
    : ITransactionRepository
{
    public Task<Transaction?> GetAsync(int id)
    {
        return db.Transactions
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<IReadOnlyList<Transaction>> ListRecentlyAddedAsync(int count)
    {
        // The generated ID preserves insertion order even for backdated entries.
        return await db.Transactions
            .AsNoTracking()
            .Include(t => t.Category)
            .OrderByDescending(t => t.Id)
            .Take(count)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Transaction>> ListAsync(
        TransactionFilter filter)
    {
        IQueryable<Transaction> query = db.Transactions
            .Include(t => t.Category)
            .AsNoTracking();

        if (filter.From.HasValue)
            query = query.Where(t => t.Date >= filter.From.Value);

        if (filter.To.HasValue)
            query = query.Where(t => t.Date <= filter.To.Value);

        if (filter.Type.HasValue)
            query = query.Where(t => t.Category.Type == filter.Type.Value);

        if (filter.CategoryId.HasValue)
            query = query.Where(t => t.CategoryId == filter.CategoryId.Value);

        return await query
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.Id)
            .ToListAsync();
    }

    public async Task AddAsync(Transaction transaction)
    {
        db.Transactions.Add(transaction);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Transaction transaction)
    {
        db.Transactions.Update(transaction);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Transaction transaction)
    {
        db.Transactions.Remove(transaction);
        await db.SaveChangesAsync();
    }
}
