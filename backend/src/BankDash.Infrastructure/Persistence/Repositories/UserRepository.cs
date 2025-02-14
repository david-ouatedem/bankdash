using BankDash.Domain.Entities;
using BankDash.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BankDash.Infrastructure.Persistence.Repositories;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext db) : base(db) { }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        await _set.FirstOrDefaultAsync(u => u.Email == email.ToLowerInvariant(), ct);

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default) =>
        await _set.AnyAsync(u => u.Email == email.ToLowerInvariant(), ct);
}
