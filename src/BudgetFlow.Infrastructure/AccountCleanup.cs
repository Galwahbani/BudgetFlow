using System.Data.Common;
using BudgetFlow.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BudgetFlow.Infrastructure;

public sealed class AccountCleanup(
    AccountDbContext accounts,
    AccountFiles files,
    ILogger<AccountCleanup> logger) : IAccountCleanup
{
    public async Task RetryPendingAsync(CancellationToken cancellationToken)
    {
        var pendingIds = await accounts.PendingAccountCleanups
            .Select(item => item.AccountId)
            .ToListAsync(cancellationToken);

        foreach (var id in pendingIds)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await TryCompleteAsync(id, cancellationToken);
        }
    }

    internal async Task<bool> TryCompleteAsync(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var pending = accounts.PendingAccountCleanups.Where(item => item.AccountId == id);
            if (!await pending.AnyAsync(cancellationToken))
                return true;

            // Refuse to touch live accounts, including after a partial restore.
            if (id == Guid.Empty || await accounts.Users.AnyAsync(u => u.Id == id, cancellationToken))
            {
                logger.LogError("Cleanup skipped because the account ID is invalid or still active.");
                return false;
            }

            string db = files.DatabasePath(id);
            string photo = files.PhotoPath(id);
            string[] paths = [db, db + "-wal", db + "-shm", db + "-journal", photo, photo + ".tmp"];
            bool complete = true;
            foreach (string path in paths)
            {
                try
                {
                    File.Delete(path);
                }
                catch (DirectoryNotFoundException)
                {
                    // For example, no avatar directory was ever created.
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    complete = false;
                }
            }

            if (!complete)
            {
                logger.LogWarning("Account files remain queued for cleanup.");
                return false;
            }

            // A concurrent retry can already have removed this row.
            await pending.ExecuteDeleteAsync(cancellationToken);
            return true;
        }
        catch (DbException)
        {
            logger.LogWarning("The cleanup queue could not be updated. Cleanup will retry.");
            return false;
        }
    }
}
