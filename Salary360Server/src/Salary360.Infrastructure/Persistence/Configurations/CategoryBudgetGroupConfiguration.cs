using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Salary360.Domain.Entities;
using Salary360.Infrastructure.Identity;

namespace Salary360.Infrastructure.Persistence.Configurations;

public sealed class CategoryBudgetGroupConfiguration : IEntityTypeConfiguration<CategoryBudgetGroup>
{
    public void Configure(EntityTypeBuilder<CategoryBudgetGroup> builder)
    {
        builder.ToTable("CategoryBudgetGroups");
        builder.HasKey(group => group.Id);
        builder.HasIndex(group => new { group.UserId, group.CategoryId }).IsUnique();

        builder.Property(group => group.Group).HasConversion<string>().HasMaxLength(16).IsRequired();

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(group => group.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<ExpenseCategory>()
            .WithMany()
            .HasForeignKey(group => group.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
