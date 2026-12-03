using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Salary360.Domain.Entities;
using Salary360.Infrastructure.Identity;

namespace Salary360.Infrastructure.Persistence.Configurations;

public sealed class FinancialProfileConfiguration : IEntityTypeConfiguration<FinancialProfile>
{
    public void Configure(EntityTypeBuilder<FinancialProfile> builder)
    {
        builder.ToTable("FinancialProfiles");
        builder.HasKey(profile => profile.Id);
        builder.HasIndex(profile => profile.UserId).IsUnique();

        builder.Property(profile => profile.TargetSavingsRatePercent).HasPrecision(5, 2).IsRequired();
        builder.Property(profile => profile.AllocationModel).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(profile => profile.NeedsPercent).HasPrecision(5, 2).IsRequired();
        builder.Property(profile => profile.WantsPercent).HasPrecision(5, 2).IsRequired();
        builder.Property(profile => profile.FuturePercent).HasPrecision(5, 2).IsRequired();
        builder.Property(profile => profile.DefaultInvestmentAnnualRatePercent).HasPrecision(6, 2);
        builder.Property(profile => profile.Notes).HasMaxLength(FinancialProfile.MaxNotesLength);
        builder.Property(profile => profile.CreatedAtUtc).IsRequired();
        builder.Property(profile => profile.UpdatedAtUtc).IsRequired();
        builder.Ignore(profile => profile.DomainEvents);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(profile => profile.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Goal>()
            .WithMany()
            .HasForeignKey(profile => profile.EmergencyGoalId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
