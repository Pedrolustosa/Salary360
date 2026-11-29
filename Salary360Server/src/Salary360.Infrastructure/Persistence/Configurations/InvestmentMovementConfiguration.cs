using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Salary360.Domain.Entities;

namespace Salary360.Infrastructure.Persistence.Configurations;

public sealed class InvestmentMovementConfiguration : IEntityTypeConfiguration<InvestmentMovement>
{
    public void Configure(EntityTypeBuilder<InvestmentMovement> builder)
    {
        builder.ToTable("InvestmentMovements");
        builder.HasKey(movement => movement.Id);
        builder.HasIndex(movement => new { movement.InvestmentId, movement.Year, movement.Month });

        builder.Property(movement => movement.Kind).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(movement => movement.Amount).HasPrecision(18, 2).IsRequired();
        builder.Property(movement => movement.Note).HasMaxLength(InvestmentMovement.MaxNoteLength);
        builder.Property(movement => movement.CreatedAtUtc).IsRequired();
    }
}
