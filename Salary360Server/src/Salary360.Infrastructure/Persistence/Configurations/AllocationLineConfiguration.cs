using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Salary360.Domain.Entities;

namespace Salary360.Infrastructure.Persistence.Configurations;

public sealed class AllocationLineConfiguration : IEntityTypeConfiguration<AllocationLine>
{
    public void Configure(EntityTypeBuilder<AllocationLine> builder)
    {
        builder.ToTable("AllocationLines");
        builder.HasKey(line => line.Id);
        builder.HasIndex(line => line.GoalId);
        builder.HasIndex(line => line.InvestmentId);

        builder.Property(line => line.Name).HasMaxLength(AllocationLine.MaxNameLength).IsRequired();
        builder.Property(line => line.Type).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(line => line.Amount).HasPrecision(18, 2).IsRequired();

        builder.HasOne<Goal>()
            .WithMany()
            .HasForeignKey(line => line.GoalId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);

        builder.HasOne<Investment>()
            .WithMany()
            .HasForeignKey(line => line.InvestmentId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);
    }
}

