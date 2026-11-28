using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Salary360.Domain.Entities;

namespace Salary360.Infrastructure.Persistence.Configurations;

public sealed class FinancingCostConfiguration : IEntityTypeConfiguration<FinancingCost>
{
    public void Configure(EntityTypeBuilder<FinancingCost> builder)
    {
        builder.ToTable("FinancingCosts");
        builder.HasKey(cost => cost.Id);
        builder.HasIndex(cost => cost.ProposalId);

        builder.Property(cost => cost.Name).HasMaxLength(FinancingCost.MaxNameLength).IsRequired();
        builder.Property(cost => cost.Amount).HasPrecision(18, 2).IsRequired();
    }
}
