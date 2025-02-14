using BankDash.Domain.Entities;

namespace BankDash.Domain.Interfaces;

public interface IAccountRepository : IRepository<Account>
{
    Task<(IReadOnlyList<Account> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, string? search, CancellationToken ct = default);
}
