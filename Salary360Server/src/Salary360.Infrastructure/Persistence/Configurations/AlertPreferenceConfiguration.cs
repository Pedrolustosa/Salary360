using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Salary360.Domain.Entities;

namespace Salary360.Infrastructure.Persistence.Configurations;

public sealed class AlertPreferenceConfiguration : IEntityTypeConfiguration<AlertPreference>
{
    public void Configure(EntityTypeBuilder<AlertPreference> builder)
    {
        builder.ToTable("AlertPreferences");
        builder.HasKey(preference => preference.Id);
        builder.HasIndex(preference => preference.UserId).IsUnique();

        builder.Property(preference => preference.MinimumEmailSeverity).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(preference => preference.EnabledCategories).HasConversion<int>().IsRequired();
        builder.Property(preference => preference.Language).HasMaxLength(AlertPreference.MaxLanguageLength).IsRequired();
        builder.Property(preference => preference.UpdatedAtUtc).IsRequired();

        builder.Ignore(preference => preference.DomainEvents);
    }
}