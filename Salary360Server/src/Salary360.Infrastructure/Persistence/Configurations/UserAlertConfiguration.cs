using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Salary360.Domain.Entities;

namespace Salary360.Infrastructure.Persistence.Configurations;

public sealed class UserAlertConfiguration : IEntityTypeConfiguration<UserAlert>
{
    public void Configure(EntityTypeBuilder<UserAlert> builder)
    {
        builder.ToTable("UserAlerts");
        builder.HasKey(alert => alert.Id);
        builder.HasIndex(alert => new { alert.UserId, alert.ReferenceKey }).IsUnique();
        builder.HasIndex(alert => new { alert.UserId, alert.ResolvedAtUtc, alert.DismissedAtUtc });

        builder.Property(alert => alert.Code).HasMaxLength(UserAlert.MaxCodeLength).IsRequired();
        builder.Property(alert => alert.Category).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(alert => alert.Severity).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(alert => alert.ReferenceKey).HasMaxLength(UserAlert.MaxReferenceKeyLength).IsRequired();
        builder.Property(alert => alert.ParamsJson).IsRequired();
        builder.Property(alert => alert.CreatedAtUtc).IsRequired();
        builder.Property(alert => alert.UpdatedAtUtc).IsRequired();

        builder.Ignore(alert => alert.DomainEvents);
    }
}