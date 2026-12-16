using System.Text.Json;
using BudgetFlow.Application;
using BudgetFlow.Domain;
using BudgetFlow.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BudgetFlow.IntegrationTests;

public sealed class AccountDataTests : IDisposable
{
    private readonly DirectoryInfo root = Directory.CreateTempSubdirectory("BudgetFlow.Accounts.");
    private readonly Guid id = Guid.NewGuid();
    private readonly AccountFiles files;
    private readonly ServiceProvider services;

    public AccountDataTests()
    {
        files = new AccountFiles(root.FullName);
        string privateData = Path.Combine(root.FullName, "App_Data");
        Directory.CreateDirectory(Path.Combine(privateData, "users"));

        var collection = new ServiceCollection();
        collection.AddLogging();
        collection.AddSingleton(files);
        collection.AddDbContext<AccountDbContext>(options =>
            options.UseSqlite(Connection(Path.Combine(privateData, "accounts.db"))));
        collection.AddDbContext<BudgetFlowDbContext>(options =>
            options.UseSqlite(Connection(files.DatabasePath(id))));
        collection.AddIdentityCore<IdentityUser<Guid>>()
            .AddEntityFrameworkStores<AccountDbContext>();
        collection.AddScoped<AccountDeletionService>();
        collection.AddScoped<AccountCleanup>();
        collection.AddScoped<FinancialExport>();

        services = collection.BuildServiceProvider(validateScopes: true);
        using var scope = services.CreateScope();
        var accounts = scope.ServiceProvider.GetRequiredService<AccountDbContext>();
        accounts.Database.Migrate();
        accounts.Users.Add(new IdentityUser<Guid> { Id = id, UserName = "TestPerson" });
        accounts.SaveChanges();
        var finances = scope.ServiceProvider.GetRequiredService<BudgetFlowDbContext>();
        finances.Database.Migrate();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task PartialCleanup_RetriesInFreshScopeAndLeavesOtherFilesAlone(bool blockPhoto)
    {
        string database = files.DatabasePath(id);
        string photo = files.PhotoPath(id);
        string other = files.DatabasePath(Guid.NewGuid());
        File.WriteAllText(other, "unrelated");
        Directory.CreateDirectory(Path.GetDirectoryName(photo)!);
        File.WriteAllText(photo, "image");

        // A directory in place of one file fails deletion even for privileged test users.
        string blocked = blockPhoto ? photo + ".tmp" : database + "-journal";
        Directory.CreateDirectory(blocked);
        using (var scope = services.CreateScope())
        {
            var deletion = scope.ServiceProvider.GetRequiredService<AccountDeletionService>();
            Assert.Equal(AccountDeletionResult.CleanupPending, await deletion.DeleteAsync(id));
        }

        Assert.False(File.Exists(database));
        Assert.False(File.Exists(photo));
        Directory.Delete(blocked);
        File.WriteAllText(blocked, "residual");
        using var retryScope = services.CreateScope();
        var accounts = retryScope.ServiceProvider.GetRequiredService<AccountDbContext>();
        Assert.False(await accounts.Users.AnyAsync());
        Assert.Equal(id, (await accounts.PendingAccountCleanups.SingleAsync()).AccountId);

        var cleanup = retryScope.ServiceProvider.GetRequiredService<AccountCleanup>();
        await cleanup.RetryPendingAsync(CancellationToken.None);
        await cleanup.RetryPendingAsync(CancellationToken.None);
        Assert.False(File.Exists(blocked));
        Assert.False(await accounts.PendingAccountCleanups.AnyAsync());
        Assert.Equal("unrelated", File.ReadAllText(other));
    }

    [Fact]
    public async Task ImmediateCleanup_RemovesDatabaseAndJournalsWithoutAnAvatarDirectory()
    {
        string path = files.DatabasePath(id);
        string[] paths = [path, path + "-wal", path + "-shm", path + "-journal"];
        foreach (var journal in paths.Skip(1))
            File.WriteAllText(journal, "residual");

        using var scope = services.CreateScope();
        var deletion = scope.ServiceProvider.GetRequiredService<AccountDeletionService>();
        Assert.Equal(AccountDeletionResult.Completed, await deletion.DeleteAsync(id));
        var accounts = scope.ServiceProvider.GetRequiredService<AccountDbContext>();
        Assert.False(await accounts.Users.AnyAsync());
        Assert.False(await accounts.PendingAccountCleanups.AnyAsync());
        Assert.All(paths, file => Assert.False(File.Exists(file)));
    }

    [Fact]
    public async Task QueueWriteFailure_RollsBackIdentityDeletionAndPreservesFiles()
    {
        using (var scope = services.CreateScope())
        {
            var accounts = scope.ServiceProvider.GetRequiredService<AccountDbContext>();
            await accounts.Database.ExecuteSqlRawAsync("""
                CREATE TRIGGER FailScheduling BEFORE INSERT ON PendingAccountCleanups
                BEGIN
                    SELECT RAISE(ABORT, 'queue unavailable');
                END;
                """);
            var deletion = scope.ServiceProvider.GetRequiredService<AccountDeletionService>();
            Assert.Equal(AccountDeletionResult.Failed, await deletion.DeleteAsync(id));
        }

        using var check = services.CreateScope();
        var current = check.ServiceProvider.GetRequiredService<AccountDbContext>();
        Assert.True(await current.Users.AnyAsync(user => user.Id == id));
        Assert.False(await current.PendingAccountCleanups.AnyAsync());
        Assert.True(File.Exists(files.DatabasePath(id)));
    }

    [Fact]
    public async Task StaleQueueEntry_CannotRemoveAnActiveAccountsFiles()
    {
        using var scope = services.CreateScope();
        var accounts = scope.ServiceProvider.GetRequiredService<AccountDbContext>();
        accounts.PendingAccountCleanups.Add(new PendingAccountCleanup { AccountId = id });
        await accounts.SaveChangesAsync();

        var cleanup = scope.ServiceProvider.GetRequiredService<AccountCleanup>();
        await cleanup.RetryPendingAsync(CancellationToken.None);
        Assert.True(File.Exists(files.DatabasePath(id)));
        Assert.True(await accounts.Users.AnyAsync(user => user.Id == id));
        Assert.True(await accounts.PendingAccountCleanups.AnyAsync());
    }

    [Fact]
    public async Task MismatchedFinancialDatabase_RejectsBothDeletionAndExport()
    {
        using var scope = services.CreateScope();
        var deletion = scope.ServiceProvider.GetRequiredService<AccountDeletionService>();
        var export = scope.ServiceProvider.GetRequiredService<FinancialExport>();
        var otherId = Guid.NewGuid();
        await Assert.ThrowsAsync<InvalidOperationException>(() => deletion.DeleteAsync(otherId));
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            export.ExportAsync(otherId, CancellationToken.None));

        Assert.True(File.Exists(files.DatabasePath(id)));
        var accounts = scope.ServiceProvider.GetRequiredService<AccountDbContext>();
        Assert.True(await accounts.Users.AnyAsync(user => user.Id == id));
    }

    [Fact]
    public async Task FinancialExport_PreservesCentsAndOnlyIncludesTheFiveFinancialTables()
    {
        using var scope = services.CreateScope();
        var finances = scope.ServiceProvider.GetRequiredService<BudgetFlowDbContext>();
        var category = await finances.Categories.SingleAsync(c => c.Id == 1);
        finances.Transactions.Add(new Transaction(12345, new DateOnly(2026, 12, 4), category));
        await finances.SaveChangesAsync();

        var export = scope.ServiceProvider.GetRequiredService<FinancialExport>();
        using var json = JsonDocument.Parse(await export.ExportAsync(id, CancellationToken.None));
        var envelope = json.RootElement;
        Assert.Equal(1, envelope.GetProperty("formatVersion").GetInt32());
        Assert.Equal("EUR", envelope.GetProperty("currency").GetString());
        Assert.Equal("cent", envelope.GetProperty("moneyUnit").GetString());
        var data = envelope.GetProperty("data");
        string[] expected = ["Categories", "Transactions", "Budgets", "SavingsGoals", "SavingsContributions"];
        Assert.Equal(expected, data.EnumerateObject().Select(property => property.Name));
        var row = Assert.Single(data.GetProperty("Transactions").EnumerateArray());
        Assert.Equal(12345L, row.GetProperty("AmountCents").GetInt64());
        Assert.Equal(JsonValueKind.Null, row.GetProperty("Description").ValueKind);
    }

    private static string Connection(string path) => new SqliteConnectionStringBuilder
    {
        DataSource = path,
        ForeignKeys = true,
        Pooling = false
    }.ToString();

    public void Dispose()
    {
        services.Dispose();
        root.Delete(recursive: true);
    }
}
