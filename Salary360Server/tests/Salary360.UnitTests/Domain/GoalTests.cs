using Salary360.Domain.Common;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Domain;

public sealed class GoalTests
{
    [Fact]
    public void Withdrawal_AboveSaved_ThrowsInsufficientSaved()
    {
        var goal = CreateGoal(initial: 100m);
        var exception = Assert.Throws<DomainException>(() =>
            goal.AddContribution(ContributionKind.Withdrawal, 150m, 2024, 6, null, DateTime.UtcNow));
        Assert.Equal("insufficient_saved", exception.Code);
    }

    [Fact]
    public void ArchivedGoal_BlocksContributions()
    {
        var goal = CreateGoal(initial: 100m);
        goal.SetArchived(true, DateTime.UtcNow);
        var exception = Assert.Throws<DomainException>(() =>
            goal.AddContribution(ContributionKind.Deposit, 50m, 2024, 6, null, DateTime.UtcNow));
        Assert.Equal("goal_archived", exception.Code);
    }

    [Fact]
    public void SavedAmount_IsDerived()
    {
        var goal = CreateGoal(initial: 200m);
        goal.AddContribution(ContributionKind.Deposit, 100m, 2024, 5, null, DateTime.UtcNow);
        goal.AddContribution(ContributionKind.Withdrawal, 50m, 2024, 6, null, DateTime.UtcNow);
        Assert.Equal(250m, goal.SavedAmount);
    }

    private static Goal CreateGoal(decimal initial)
        => new(
            Guid.NewGuid(),
            "Test",
            GoalType.EmergencyFund,
            1000m,
            initial,
            2024,
            1,
            2025,
            12,
            CategoryColor.Green,
            CategoryIcon.Banknotes,
            null,
            DateTime.UtcNow);
}
