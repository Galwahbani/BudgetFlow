namespace BudgetFlow.Application;

public interface IFinancialExport
{
    Task<byte[]> ExportAsync(Guid accountId, CancellationToken cancellationToken);
}
