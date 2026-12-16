using System.Data.Common;
using BudgetFlow.Application;

namespace BudgetFlow.Web.Services;

public sealed class AccountCleanupWorker(
    IServiceScopeFactory scopes,
    ILogger<AccountCleanupWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(5));
        do
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                var cleanup = scope.ServiceProvider.GetRequiredService<IAccountCleanup>();
                await cleanup.RetryPendingAsync(stoppingToken);
            }
            catch (DbException)
            {
                logger.LogWarning("The account cleanup queue is unavailable. Cleanup will retry.");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
