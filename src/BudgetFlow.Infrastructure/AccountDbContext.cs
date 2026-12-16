using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BudgetFlow.Infrastructure;

/// <summary>
/// Stores authentication data independently of financial records.
/// </summary>
public class AccountDbContext(
    DbContextOptions<AccountDbContext> options)
    : IdentityDbContext<IdentityUser<Guid>,
        IdentityRole<Guid>, Guid>(options)
{
    public DbSet<PendingAccountCleanup> PendingAccountCleanups =>
        Set<PendingAccountCleanup>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        var cleanup = builder.Entity<PendingAccountCleanup>();
        cleanup.HasKey(item => item.AccountId);
        cleanup.Property(item => item.AccountId).ValueGeneratedNever();
    }
}

// Cleanup must survive deletion of the Identity row, so there is no FK.
public sealed class PendingAccountCleanup
{
    public Guid AccountId { get; init; }
}
