using BankDash.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankDash.Infrastructure.Persistence.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.AccountNumber).IsRequired().HasMaxLength(20);
        builder.HasIndex(a => a.AccountNumber).IsUnique();

        builder.Property(a => a.ClientName).IsRequired().HasMaxLength(200);
        builder.Property(a => a.ClientEmail).IsRequired().HasMaxLength(256);

        builder.Property(a => a.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.ComplexProperty(a => a.Balance, money =>
        {
            money.Property(m => m.Amount).HasColumnName("balance_amount").HasPrecision(18, 2);
            money.Property(m => m.Currency).HasColumnName("balance_currency").HasMaxLength(3);
        });

        builder.HasMany(a => a.Transactions)
            .WithOne()
            .HasForeignKey(t => t.AccountId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
