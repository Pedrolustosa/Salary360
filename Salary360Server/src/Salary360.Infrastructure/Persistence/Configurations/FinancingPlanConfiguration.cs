using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Salary360.Domain.Entities;

namespace Salary360.Infrastructure.Persistence.Configurations;

public sealed class FinancingPlanConfiguration : IEntityTypeConfiguration<FinancingPlan>
{
    public void Configure(EntityTypeBuilder<FinancingPlan> builder)
    {
        builder.ToTable("FinancingPlans");
        builder.HasKey(plan => plan.Id);
        builder.HasIndex(plan => plan.UserId);

        builder.Property(plan => plan.Name).HasMaxLength(FinancingPlan.MaxNameLength).IsRequired();
        builder.Property(plan => plan.AssetType).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(plan => plan.AssetValue).HasPrecision(18, 2).IsRequired();
        builder.Property(plan => plan.DownPayment).HasPrecision(18, 2).IsRequired();
        builder.Property(plan => plan.Notes).HasMaxLength(FinancingPlan.MaxNotesLength);
        builder.Property(plan => plan.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(plan => plan.CreatedAtUtc).IsRequired();
        builder.Property(plan => plan.UpdatedAtUtc).IsRequired();

        builder.Ignore(plan => plan.DomainEvents);

        builder.HasOne<Goal>()
            .WithMany()
            .HasForeignKey(plan => plan.DownPaymentGoalId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(plan => plan.Proposals)
            .WithOne()
            .HasForeignKey(proposal => proposal.PlanId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasMany(plan => plan.ExtraPayments)
            .WithOne()
            .HasForeignKey(extra => extra.PlanId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.Navigation(plan => plan.Proposals)
            .HasField("_proposals")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Navigation(plan => plan.ExtraPayments)
            .HasField("_extraPayments")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
