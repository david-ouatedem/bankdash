using BankDash.Domain.Entities;
using BankDash.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BankDash.Infrastructure.Persistence.Repositories;

public class AccountRepository : BaseRepository<Account>, IAccountRepository
{
    public AccountRepository(AppDbContext db) : base(db) { }

    public async Task<(IReadOnlyList<Account> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, string? search, CancellationToken ct = default)
    {
        var query = _set.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.ToLowerInvariant();
            query = query.Where(a =>
                a.ClientName.ToLower().Contains(s) ||
                a.ClientEmail.ToLower().Contains(s) ||
                a.AccountNumber.ToLower().Contains(s));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(a => a.ClientName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, total);
    }
}
