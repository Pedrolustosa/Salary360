using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Salary360.Domain.Entities;

namespace Salary360.Infrastructure.Persistence.Configurations;

public sealed class GoalContributionConfiguration : IEntityTypeConfiguration<GoalContribution>
{
    public void Configure(EntityTypeBuilder<GoalContribution> builder)
    {
        builder.ToTable("GoalContributions");
        builder.HasKey(contribution => contribution.Id);
        builder.HasIndex(contribution => new { contribution.GoalId, contribution.Year, contribution.Month });

        builder.Property(contribution => contribution.Kind).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(contribution => contribution.Amount).HasPrecision(18, 2).IsRequired();
        builder.Property(contribution => contribution.Note).HasMaxLength(GoalContribution.MaxNoteLength);
        builder.Property(contribution => contribution.CreatedAtUtc).IsRequired();
    }
}
