using System.Data.Common;
using BudgetFlow.Application;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BudgetFlow.Infrastructure;

public sealed class AccountDeletionService(
    AccountDbContext accounts,
    BudgetFlowDbContext finances,
    UserManager<IdentityUser<Guid>> users,
    AccountFiles files,
    AccountCleanup cleanup,
    ILogger<AccountDeletionService> logger) : IAccountDeletionService
{
    public async Task<AccountDeletionResult> DeleteAsync(Guid accountId)
    {
        files.VerifyDatabase(finances, accountId);
        await finances.Database.CloseConnectionAsync();

        try
        {
            // Identity and the cleanup queue share the scoped AccountDbContext.
            // A crash cannot commit deletion without a durable retry record.
            await using var transaction = await accounts.Database.BeginTransactionAsync();
            var user = await users.FindByIdAsync(accountId.ToString());
            if (user is null || !(await users.DeleteAsync(user)).Succeeded)
                return AccountDeletionResult.Failed;

            accounts.PendingAccountCleanups.Add(
                new PendingAccountCleanup { AccountId = accountId });
            await accounts.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (Exception ex) when (ex is DbException or DbUpdateException)
        {
            logger.LogError("Account deletion and cleanup scheduling failed.");
            return AccountDeletionResult.Failed;
        }

        return await cleanup.TryCompleteAsync(accountId, CancellationToken.None)
            ? AccountDeletionResult.Completed
            : AccountDeletionResult.CleanupPending;
    }
}
