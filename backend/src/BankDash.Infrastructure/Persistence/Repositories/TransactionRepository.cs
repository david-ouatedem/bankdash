using BankDash.Domain.Entities;
using BankDash.Domain.Enums;
using BankDash.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BankDash.Infrastructure.Persistence.Repositories;

public class TransactionRepository : BaseRepository<Transaction>, ITransactionRepository
{
    public TransactionRepository(AppDbContext db) : base(db) { }

    public async Task<(IReadOnlyList<Transaction> Items, int TotalCount)> GetFilteredAsync(
        Guid? accountId, DateTime? from, DateTime? to,
        decimal? minAmount, decimal? maxAmount, TransactionType? type,
        int page, int pageSize, CancellationToken ct = default)
    {
        var query = _set.AsQueryable();

        if (accountId.HasValue) query = query.Where(t => t.AccountId == accountId.Value);
        if (from.HasValue) query = query.Where(t => t.ExecutedAt >= from.Value);
        if (to.HasValue) query = query.Where(t => t.ExecutedAt <= to.Value);
        if (minAmount.HasValue) query = query.Where(t => t.Amount.Amount >= minAmount.Value);
        if (maxAmount.HasValue) query = query.Where(t => t.Amount.Amount <= maxAmount.Value);
        if (type.HasValue) query = query.Where(t => t.Type == type.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(t => t.ExecutedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task<IReadOnlyList<Transaction>> GetByAccountIdAsync(Guid accountId, int limit = 10, CancellationToken ct = default) =>
        await _set
            .Where(t => t.AccountId == accountId)
            .OrderByDescending(t => t.ExecutedAt)
            .Take(limit)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Transaction>> GetAllForExportAsync(Guid? accountId, DateTime? from, DateTime? to, CancellationToken ct = default)
    {
        var query = _set.AsQueryable();
        if (accountId.HasValue) query = query.Where(t => t.AccountId == accountId.Value);
        if (from.HasValue) query = query.Where(t => t.ExecutedAt >= from.Value);
        if (to.HasValue) query = query.Where(t => t.ExecutedAt <= to.Value);
        return await query.OrderByDescending(t => t.ExecutedAt).ToListAsync(ct);
    }
}
