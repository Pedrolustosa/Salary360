using Salary360.Application.Goals.Enums;
using Salary360.Application.Goals.Services;
using Salary360.Domain.Common;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Financing;

public sealed class DownPaymentFundingTests
{
    private readonly GoalPaceEvaluator paceEvaluator = new();

    [Fact]
    public void SavedAboveDownPayment_CoversDeadline()
    {
        var goal = CreateGoal(initial: 30000m);
        var saved = goal.SavedAmount;
        var downPayment = 25000m;
        var expected = paceEvaluator.CalculateExpectedSaved(
            goal.InitialAmount, downPayment, goal.StartYear, goal.StartMonth,
            goal.DeadlineYear, goal.DeadlineMonth, 2025, 6);
        var pace = paceEvaluator.Evaluate(
            saved, downPayment, expected, 2025, 6, goal.DeadlineYear, goal.DeadlineMonth);

        Assert.True(saved >= downPayment);
        Assert.Equal(GoalPace.Completed, pace);
        Assert.Equal(0m, Money.Round(Math.Max(0m, downPayment - saved)));
    }

    [Fact]
    public void BehindPace_DoesNotCover()
    {
        var goal = CreateGoal(initial: 100m);
        var downPayment = 50000m;
        var expected = paceEvaluator.CalculateExpectedSaved(
            goal.InitialAmount, downPayment, goal.StartYear, goal.StartMonth,
            goal.DeadlineYear, goal.DeadlineMonth, 2025, 6);
        var pace = paceEvaluator.Evaluate(
            goal.SavedAmount, downPayment, expected, 2025, 6, goal.DeadlineYear, goal.DeadlineMonth);

        Assert.Equal(GoalPace.Behind, pace);
        var covers = goal.SavedAmount >= downPayment
            || pace is GoalPace.Ahead or GoalPace.OnTrack or GoalPace.Completed;
        Assert.False(covers);
    }

    private static Goal CreateGoal(decimal initial)
        => new(
            Guid.NewGuid(),
            "Home down payment",
            GoalType.Property,
            50000m,
            initial,
            2024,
            1,
            2026,
            12,
            CategoryColor.Blue,
            CategoryIcon.Home,
            null,
            DateTime.UtcNow);
}
