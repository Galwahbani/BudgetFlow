using BudgetFlow.Domain;

namespace BudgetFlow.Application;

/// <summary>
/// Defines storage operations for monthly budgets.
/// </summary>
public interface IBudgetRepository
{
    Task<Budget?> GetAsync(int id);
    Task<IReadOnlyList<Budget>> ListAsync(DateOnly month);
    Task<bool> ExistsAsync(DateOnly month, int? categoryId);
    Task AddAsync(Budget budget);
    Task UpdateAsync(Budget budget);
    Task DeleteAsync(Budget budget);
}
