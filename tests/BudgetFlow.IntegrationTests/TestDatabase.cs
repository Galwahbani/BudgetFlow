using BudgetFlow.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BudgetFlow.IntegrationTests;

internal sealed class TestDatabase : IDisposable
{
    private readonly string _directory;
    private readonly string _connectionString;

    public TestDatabase()
    {
        _directory = Path.Combine(
            Path.GetTempPath(),
            "BudgetFlow.Tests",
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(_directory);

        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(_directory, "test.db"),
            ForeignKeys = true,
            Pooling = false
        }.ToString();

        try
        {
            using var context = CreateContext();
            context.Database.Migrate();
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    public BudgetFlowDbContext CreateContext()
    {
        var options =
            new DbContextOptionsBuilder<BudgetFlowDbContext>()
                .UseSqlite(_connectionString)
                .Options;

        return new BudgetFlowDbContext(options);
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
            Directory.Delete(_directory, recursive: true);
    }
}