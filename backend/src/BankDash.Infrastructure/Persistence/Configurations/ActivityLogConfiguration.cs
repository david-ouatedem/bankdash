using BankDash.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankDash.Infrastructure.Persistence.Configurations;

public class ActivityLogConfiguration : IEntityTypeConfiguration<ActivityLog>
{
    public void Configure(EntityTypeBuilder<ActivityLog> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.UserEmail).IsRequired().HasMaxLength(256);
        builder.Property(a => a.Action).IsRequired().HasMaxLength(100);
        builder.Property(a => a.Resource).IsRequired().HasMaxLength(200);
        builder.Property(a => a.IpAddress).HasMaxLength(45);
        builder.HasIndex(a => a.OccurredAt);
        builder.HasIndex(a => a.UserId);
    }
}
