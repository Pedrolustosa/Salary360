using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Salary360.Domain.Entities;

namespace Salary360.Infrastructure.Persistence.Configurations;

public sealed class InvestmentConfiguration : IEntityTypeConfiguration<Investment>
{
    public void Configure(EntityTypeBuilder<Investment> builder)
    {
        builder.ToTable("Investments");
        builder.HasKey(investment => investment.Id);
        builder.HasIndex(investment => new { investment.UserId, investment.IsArchived });
        builder.HasIndex(investment => investment.UserId);

        builder.Property(investment => investment.Name).HasMaxLength(Investment.MaxNameLength).IsRequired();
        builder.Property(investment => investment.Type).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(investment => investment.Institution).HasMaxLength(Investment.MaxInstitutionLength);
        builder.Property(investment => investment.ColorKey).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(investment => investment.IconKey).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(investment => investment.Notes).HasMaxLength(Investment.MaxNotesLength);
        builder.Property(investment => investment.CreatedAtUtc).IsRequired();
        builder.Property(investment => investment.UpdatedAtUtc).IsRequired();

        builder.Ignore(investment => investment.NetInvested);
        builder.Ignore(investment => investment.CurrentValue);
        builder.Ignore(investment => investment.Result);
        builder.Ignore(investment => investment.IsEstimatedFromCost);
        builder.Ignore(investment => investment.DomainEvents);

        builder.HasMany(investment => investment.Movements)
            .WithOne()
            .HasForeignKey(movement => movement.InvestmentId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasMany(investment => investment.Valuations)
            .WithOne()
            .HasForeignKey(valuation => valuation.InvestmentId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.Navigation(investment => investment.Movements)
            .HasField("_movements")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Navigation(investment => investment.Valuations)
            .HasField("_valuations")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
