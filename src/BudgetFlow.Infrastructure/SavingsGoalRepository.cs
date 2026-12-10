using BudgetFlow.Application;
using BudgetFlow.Domain;
using Microsoft.EntityFrameworkCore;

namespace BudgetFlow.Infrastructure;

public class SavingsGoalRepository(BudgetFlowDbContext db)
    : ISavingsGoalRepository
{
    public Task<SavingsGoal?> GetAsync(int id)
        => db.SavingsGoals
            .Include(g => g.Contributions)
            .FirstOrDefaultAsync(g => g.Id == id);

    public async Task<IReadOnlyList<SavingsGoal>> ListAsync()
        => await db.SavingsGoals
            .AsNoTracking()
            .Include(g => g.Contributions)
            .OrderBy(g => g.Priority)
            .ThenBy(g => g.Id)
            .ToListAsync();

    public async Task AddAsync(SavingsGoal goal)
    {
        db.SavingsGoals.Add(goal);
        await db.SaveChangesAsync();
    }

    public async Task SaveAsync()
        => await db.SaveChangesAsync();

    public async Task DeleteAsync(SavingsGoal goal)
    {
        db.SavingsGoals.Remove(goal);
        await db.SaveChangesAsync();
    }
}
