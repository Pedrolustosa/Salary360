using Salary360.Application.Goals;
using Salary360.Application.Goals.Enums;
using Salary360.Application.Goals.Services;
using Salary360.Domain.Common;

namespace Salary360.UnitTests.Application.Goals;

public sealed class GoalPaceEvaluatorTests
{
    private readonly GoalPaceEvaluator evaluator = new();

    [Fact]
    public void Evaluate_Completed_WhenSavedReachesTarget()
        => Assert.Equal(
            GoalPace.Completed,
            evaluator.Evaluate(1000m, 1000m, 500m, 2024, 6, 2024, 12));

    [Fact]
    public void Evaluate_Overdue_WhenDeadlinePassedWithoutCompletion()
        => Assert.Equal(
            GoalPace.Overdue,
            evaluator.Evaluate(400m, 1000m, 1000m, 2025, 2, 2024, 12));

    [Fact]
    public void Evaluate_AheadBehindOnTrack_AtToleranceBoundaries()
    {
        var target = 1000m;
        var expected = 500m;
        var tolerance = Money.Round(target * GoalPaceConstants.ToleranceRatio);

        Assert.Equal(
            GoalPace.Ahead,
            evaluator.Evaluate(expected + tolerance + 0.01m, target, expected, 2024, 6, 2024, 12));
        Assert.Equal(
            GoalPace.Behind,
            evaluator.Evaluate(expected - tolerance - 0.01m, target, expected, 2024, 6, 2024, 12));
        Assert.Equal(
            GoalPace.OnTrack,
            evaluator.Evaluate(expected + tolerance, target, expected, 2024, 6, 2024, 12));
    }

    [Fact]
    public void CalculateExpectedSaved_LinearBetweenStartAndDeadline()
    {
        var expected = evaluator.CalculateExpectedSaved(0m, 1200m, 2024, 1, 2024, 12, 2024, 6);
        Assert.Equal(600m, expected);
    }
}
