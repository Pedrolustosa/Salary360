using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Salary360.Domain.Entities;

namespace Salary360.Infrastructure.Persistence.Configurations;

public sealed class FinancingProposalConfiguration : IEntityTypeConfiguration<FinancingProposal>
{
    public void Configure(EntityTypeBuilder<FinancingProposal> builder)
    {
        builder.ToTable("FinancingProposals");
        builder.HasKey(proposal => proposal.Id);
        builder.HasIndex(proposal => proposal.PlanId);
        builder.HasIndex(proposal => new { proposal.PlanId, proposal.Institution }).IsUnique();

        builder.Property(proposal => proposal.Institution).HasMaxLength(FinancingProposal.MaxInstitutionLength).IsRequired();
        builder.Property(proposal => proposal.AmortizationSystem).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(proposal => proposal.RateKind).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(proposal => proposal.RatePercent).HasPrecision(18, 6).IsRequired();
        builder.Property(proposal => proposal.InsurancePercentPerMonth).HasPrecision(18, 6).IsRequired();
        builder.Property(proposal => proposal.MonthlyFee).HasPrecision(18, 2).IsRequired();
        builder.Property(proposal => proposal.Notes).HasMaxLength(FinancingProposal.MaxNotesLength);

        builder.HasMany(proposal => proposal.Costs)
            .WithOne()
            .HasForeignKey(cost => cost.ProposalId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.Navigation(proposal => proposal.Costs)
            .HasField("_costs")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
