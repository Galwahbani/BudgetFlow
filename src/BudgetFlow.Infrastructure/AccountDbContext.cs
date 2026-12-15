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
}
