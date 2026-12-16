namespace BudgetFlow.Application;

public enum AccountDeletionResult
{
    Failed,
    CleanupPending,
    Completed
}

public interface IAccountDeletionService
{
    Task<AccountDeletionResult> DeleteAsync(Guid accountId);
}

public interface IAccountCleanup
{
    Task RetryPendingAsync(CancellationToken cancellationToken);
}
