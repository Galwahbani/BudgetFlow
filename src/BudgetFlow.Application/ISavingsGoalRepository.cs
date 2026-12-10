using BudgetFlow.Domain;

namespace BudgetFlow.Application;

public interface ISavingsGoalRepository
{
    Task<SavingsGoal?> GetAsync(int id);
    Task<IReadOnlyList<SavingsGoal>> ListAsync();
    Task AddAsync(SavingsGoal goal);
    Task SaveAsync();
    Task DeleteAsync(SavingsGoal goal);
}
