using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Salary360.Domain.Entities;

namespace Salary360.Infrastructure.Persistence.Configurations;

public sealed class SalaryAllocationConfiguration : IEntityTypeConfiguration<SalaryAllocation>
{
    public void Configure(EntityTypeBuilder<SalaryAllocation> builder)
    {
        builder.ToTable("SalaryAllocations");
        builder.HasKey(allocation => allocation.Id);
        builder.HasIndex(allocation => new { allocation.UserId, allocation.Year, allocation.Month }).IsUnique();
        builder.HasIndex(allocation => allocation.UserId);

        builder.Property(allocation => allocation.CreatedAtUtc).IsRequired();
        builder.Property(allocation => allocation.UpdatedAtUtc).IsRequired();

        builder.Ignore(allocation => allocation.TotalReserve);
        builder.Ignore(allocation => allocation.TotalInvestment);
        builder.Ignore(allocation => allocation.TotalAllocated);
        builder.Ignore(allocation => allocation.DomainEvents);

        builder.HasMany(allocation => allocation.Lines)
            .WithOne()
            .HasForeignKey(line => line.SalaryAllocationId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.Navigation(allocation => allocation.Lines)
            .HasField("_lines")
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .AutoInclude();
    }
}
