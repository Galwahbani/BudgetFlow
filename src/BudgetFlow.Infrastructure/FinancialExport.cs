using System.Text.Json;
using BudgetFlow.Application;
using Microsoft.EntityFrameworkCore;

namespace BudgetFlow.Infrastructure;

public sealed class FinancialExport(BudgetFlowDbContext database, AccountFiles files)
    : IFinancialExport
{
    private static readonly string[] Tables =
        ["Categories", "Transactions", "Budgets", "SavingsGoals", "SavingsContributions"];

    public async Task<byte[]> ExportAsync(Guid accountId, CancellationToken cancellationToken)
    {
        files.VerifyDatabase(database, accountId);
        var records = new Dictionary<string, object>();

        await database.Database.OpenConnectionAsync(cancellationToken);
        try
        {
            var connection = database.Database.GetDbConnection();
            await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

            foreach (string table in Tables)
            {
                var rows = new List<Dictionary<string, object?>>();
                await using var command = connection.CreateCommand();
                command.Transaction = transaction;
                command.CommandText = $"SELECT * FROM {table} ORDER BY Id";

                await using var reader = await command.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    var row = new Dictionary<string, object?>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                    }

                    rows.Add(row);
                }

                records[table] = rows;
            }

            await transaction.CommitAsync(cancellationToken);
        }
        finally
        {
            await database.Database.CloseConnectionAsync();
        }

        var export = new
        {
            application = "BudgetFlow",
            formatVersion = 1,
            exportedAt = DateTimeOffset.UtcNow,
            currency = "EUR",
            moneyUnit = "cent",
            data = records
        };

        return JsonSerializer.SerializeToUtf8Bytes(
            export, new JsonSerializerOptions { WriteIndented = true });
    }
}
