using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Salary360.Domain.Entities;

namespace Salary360.Infrastructure.Persistence.Configurations;

public sealed class InvestmentValuationConfiguration : IEntityTypeConfiguration<InvestmentValuation>
{
    public void Configure(EntityTypeBuilder<InvestmentValuation> builder)
    {
        builder.ToTable("InvestmentValuations");
        builder.HasKey(valuation => valuation.Id);
        builder.HasIndex(valuation => new { valuation.InvestmentId, valuation.Year, valuation.Month })
            .IsUnique();

        builder.Property(valuation => valuation.MarketValue).HasPrecision(18, 2).IsRequired();
        builder.Property(valuation => valuation.CreatedAtUtc).IsRequired();
        builder.Property(valuation => valuation.UpdatedAtUtc).IsRequired();
    }
}
