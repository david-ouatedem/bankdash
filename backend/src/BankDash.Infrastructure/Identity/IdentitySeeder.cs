using BankDash.Application.Common.Interfaces;
using BankDash.Domain.Entities;
using BankDash.Domain.Enums;
using BankDash.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BankDash.Infrastructure.Identity;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var userRepo = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationUser>>();

        var adminEmail = config["Seed:AdminEmail"] ?? "admin@bankdash.local";
        if (await userRepo.ExistsByEmailAsync(adminEmail))
            return;

        var passwordHash = hasher.Hash(config["Seed:AdminPassword"] ?? "Admin@123!");
        var admin = User.Create(adminEmail, "Admin", "BankDash", passwordHash, UserRole.Admin);
        await userRepo.AddAsync(admin);
        await uow.SaveChangesAsync();
        logger.LogInformation("Seeded admin user: {Email}", adminEmail);
    }
}
