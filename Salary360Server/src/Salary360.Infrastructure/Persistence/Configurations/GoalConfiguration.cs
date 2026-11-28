using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Salary360.Domain.Entities;

namespace Salary360.Infrastructure.Persistence.Configurations;

public sealed class GoalConfiguration : IEntityTypeConfiguration<Goal>
{
    public void Configure(EntityTypeBuilder<Goal> builder)
    {
        builder.ToTable("Goals");
        builder.HasKey(goal => goal.Id);
        builder.HasIndex(goal => new { goal.UserId, goal.IsArchived });
        builder.HasIndex(goal => goal.UserId);

        builder.Property(goal => goal.Name).HasMaxLength(Goal.MaxNameLength).IsRequired();
        builder.Property(goal => goal.Type).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(goal => goal.TargetAmount).HasPrecision(18, 2).IsRequired();
        builder.Property(goal => goal.InitialAmount).HasPrecision(18, 2).IsRequired();
        builder.Property(goal => goal.ColorKey).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(goal => goal.IconKey).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(goal => goal.Notes).HasMaxLength(Goal.MaxNotesLength);
        builder.Property(goal => goal.CreatedAtUtc).IsRequired();
        builder.Property(goal => goal.UpdatedAtUtc).IsRequired();

        builder.Ignore(goal => goal.SavedAmount);
        builder.Ignore(goal => goal.RemainingAmount);
        builder.Ignore(goal => goal.Progress);
        builder.Ignore(goal => goal.IsCompleted);
        builder.Ignore(goal => goal.DomainEvents);

        builder.HasMany(goal => goal.Contributions)
            .WithOne()
            .HasForeignKey(contribution => contribution.GoalId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.Navigation(goal => goal.Contributions)
            .HasField("_contributions")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

