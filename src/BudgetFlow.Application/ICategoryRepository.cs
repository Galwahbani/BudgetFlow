using BudgetFlow.Domain;

namespace BudgetFlow.Application;

/// <summary>
/// Defines storage and integrity checks for categories.
/// </summary>
public interface ICategoryRepository
{
    Task<Category?> GetAsync(int id);
    Task<IReadOnlyList<Category>> ListAsync();
    Task<bool> ExistsNameAsync(string nameKey, TransactionType type,
        int? excludeId = null);
    Task<bool> IsReferencedAsync(int id);
    Task AddAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(Category category);
}
