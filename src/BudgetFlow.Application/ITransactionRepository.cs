using BudgetFlow.Domain;

namespace BudgetFlow.Application;

/// <summary>
/// Defines storage operations for transactions.
/// </summary>
public interface ITransactionRepository
{
    Task<Transaction?> GetAsync(int id);
    Task<IReadOnlyList<Transaction>> ListRecentlyAddedAsync(int count);
    Task<IReadOnlyList<Transaction>> ListAsync(TransactionFilter filter);
    Task AddAsync(Transaction transaction);
    Task UpdateAsync(Transaction transaction);
    Task DeleteAsync(Transaction transaction);
}

public sealed record TransactionFilter(
    DateOnly? From = null,
    DateOnly? To = null,
    TransactionType? Type = null,
    int? CategoryId = null);
