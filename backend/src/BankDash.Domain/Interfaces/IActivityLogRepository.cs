using BankDash.Domain.Entities;

namespace BankDash.Domain.Interfaces;

public interface IActivityLogRepository : IRepository<ActivityLog>
{
    Task<(IReadOnlyList<ActivityLog> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, CancellationToken ct = default);
}
