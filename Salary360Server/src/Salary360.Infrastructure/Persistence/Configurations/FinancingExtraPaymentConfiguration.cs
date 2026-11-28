using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Salary360.Domain.Entities;

namespace Salary360.Infrastructure.Persistence.Configurations;

public sealed class FinancingExtraPaymentConfiguration : IEntityTypeConfiguration<FinancingExtraPayment>
{
    public void Configure(EntityTypeBuilder<FinancingExtraPayment> builder)
    {
        builder.ToTable("FinancingExtraPayments");
        builder.HasKey(extra => extra.Id);
        builder.HasIndex(extra => extra.PlanId);
        builder.HasIndex(extra => new { extra.PlanId, extra.Year, extra.Month });

        builder.Property(extra => extra.Amount).HasPrecision(18, 2).IsRequired();
        builder.Property(extra => extra.Effect).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(extra => extra.CreatedAtUtc).IsRequired();
    }
}
