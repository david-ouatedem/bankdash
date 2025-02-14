using BankDash.Domain.Entities;
using BankDash.Domain.Enums;

namespace BankDash.Domain.Interfaces;

public interface ITransactionRepository : IRepository<Transaction>
{
    Task<(IReadOnlyList<Transaction> Items, int TotalCount)> GetFilteredAsync(
        Guid? accountId,
        DateTime? from,
        DateTime? to,
        decimal? minAmount,
        decimal? maxAmount,
        TransactionType? type,
        int page,
        int pageSize,
        CancellationToken ct = default);

    Task<IReadOnlyList<Transaction>> GetByAccountIdAsync(Guid accountId, int limit = 10, CancellationToken ct = default);
    Task<IReadOnlyList<Transaction>> GetAllForExportAsync(Guid? accountId, DateTime? from, DateTime? to, CancellationToken ct = default);
}
