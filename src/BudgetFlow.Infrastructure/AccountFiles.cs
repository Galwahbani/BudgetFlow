using Microsoft.EntityFrameworkCore;

namespace BudgetFlow.Infrastructure;

/// <summary>Derives all personal file names from the authenticated account ID.</summary>
public sealed class AccountFiles(string contentRoot)
{
    private readonly string dataDirectory = Path.Combine(contentRoot, "App_Data");

    public string DatabasePath(Guid accountId) =>
        Path.Combine(dataDirectory, "users", FileName(accountId) + ".db");

    public string PhotoPath(Guid accountId) =>
        Path.Combine(dataDirectory, "avatars", FileName(accountId) + ".jpg");

    public void VerifyDatabase(BudgetFlowDbContext database, Guid accountId)
    {
        string actual = database.Database.GetDbConnection().DataSource;
        if (!string.Equals(Path.GetFullPath(DatabasePath(accountId)),
            Path.GetFullPath(actual), StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Unexpected personal database path.");
        }
    }

    private static string FileName(Guid accountId) =>
        accountId != Guid.Empty
            ? accountId.ToString("N")
            : throw new ArgumentException("Invalid account ID.", nameof(accountId));
}
