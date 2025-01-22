using BankDash.Domain.Entities;
using BankDash.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BankDash.Infrastructure.Persistence.Repositories;

public class ActivityLogRepository : BaseRepository<ActivityLog>, IActivityLogRepository
{
    public ActivityLogRepository(AppDbContext db) : base(db) { }

    public async Task<(IReadOnlyList<ActivityLog> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, CancellationToken ct = default)
    {
        var total = await _set.CountAsync(ct);
        var items = await _set
            .OrderByDescending(a => a.OccurredAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
        return (items, total);
    }
}
