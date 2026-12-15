using BudgetFlow.Domain;

namespace BudgetFlow.Application;

/// <summary>
/// Coordinates transaction management and validation.
/// </summary>
public class TransactionService(
    ITransactionRepository transactions,
    ICategoryRepository categories)
{
    public async Task<TransactionDto> CreateAsync(TransactionInput input)
    {
        Money.ValidateEntryAmount(input.Amount);
        var amount = InputValidation.ToCents(input.Amount);
        InputValidation.ValidateDate(input.Date);

        var category = await GetCategoryAsync(input);

        var transaction = new Transaction(
            amount, input.Date, category, input.Description);

        await transactions.AddAsync(transaction);

        return ToDto(transaction);
    }

    public async Task UpdateAsync(int id, TransactionInput input)
    {
        var transaction = await FindAsync(id);
        Money.ValidateEntryAmount(input.Amount);
        var amount = InputValidation.ToCents(input.Amount);

        InputValidation.ValidateDate(input.Date);

        var category = await GetCategoryAsync(input);

        if (category.Type != transaction.Type)
            throw new InvalidOperationException(
                "Der Transaktionstyp darf nicht geändert werden.");

        transaction.Update(
            amount, input.Date, category, input.Description);

        await transactions.UpdateAsync(transaction);
    }

    public async Task DeleteAsync(int id)
    {
        var transaction = await FindAsync(id);
        await transactions.DeleteAsync(transaction);
    }

    public async Task<TransactionDto?> GetAsync(int id)
    {
        var transaction = await transactions.GetAsync(id);

        return transaction is null ? null : ToDto(transaction);
    }

    public async Task<IReadOnlyList<TransactionDto>> GetRecentForDashboardAsync()
    {
        var items = await transactions.ListRecentlyAddedAsync(3);
        return items.Select(ToDto).ToList();
    }

    public async Task<IReadOnlyList<TransactionDto>> ListAsync(
        TransactionQuery filter)
    {
        if (filter.From.HasValue && filter.To.HasValue
            && filter.From.Value > filter.To.Value)
            throw new ArgumentException(
                "Das Startdatum darf nicht nach dem Enddatum liegen.");

        TransactionType? type = filter.Type.HasValue
            ? InputValidation.ParseType(filter.Type.Value)
            : null;

        var items = await transactions.ListAsync(
            new TransactionFilter(
                filter.From, filter.To, type, filter.CategoryId));

        return items.Select(ToDto).ToList();
    }

    private async Task<Category> GetCategoryAsync(TransactionInput input)
    {
        var type = InputValidation.ParseType(input.Type);
        var category = await categories.GetAsync(input.CategoryId);

        if (category is null || category.Type != type)
            throw new ArgumentException(
                "Bitte wählen Sie eine passende Kategorie.");

        return category;
    }

    private async Task<Transaction> FindAsync(int id)
    {
        return await transactions.GetAsync(id)
            ?? throw new InvalidOperationException(
                "Die Transaktion wurde nicht gefunden.");
    }

    private static TransactionDto ToDto(Transaction item)
    {
        return new TransactionDto(
            item.Id,
            Money.ToEuros(item.AmountCents),
            item.Date,
            item.CategoryId,
            item.Category.Name,
            (int)item.Type,
            item.Description);
    }
}
