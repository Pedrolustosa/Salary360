using Salary360.Application.Goals.Enums;
using Salary360.Application.Goals.Interfaces;
using Salary360.Domain.Common;

namespace Salary360.Application.Goals.Services;

public sealed class GoalPaceEvaluator : IGoalPaceEvaluator
{
    public decimal CalculateExpectedSaved(
        decimal initialAmount,
        decimal targetAmount,
        int startYear,
        int startMonth,
        int deadlineYear,
        int deadlineMonth,
        int currentYear,
        int currentMonth)
    {
        var totalMonths = (deadlineYear - startYear) * 12 + (deadlineMonth - startMonth) + 1;
        if (totalMonths <= 0)
            return targetAmount;

        var elapsedMonths = (currentYear - startYear) * 12 + (currentMonth - startMonth) + 1;
        if (elapsedMonths <= 0)
            return initialAmount;

        if (elapsedMonths >= totalMonths)
            return targetAmount;

        var expected = initialAmount + (targetAmount - initialAmount) * elapsedMonths / totalMonths;
        return Money.Round(expected);
    }

    public GoalPace Evaluate(
        decimal savedAmount,
        decimal targetAmount,
        decimal expectedSaved,
        int currentYear,
        int currentMonth,
        int deadlineYear,
        int deadlineMonth)
    {
        if (savedAmount >= targetAmount)
            return GoalPace.Completed;

        var deadlinePassed = currentYear > deadlineYear
            || (currentYear == deadlineYear && currentMonth > deadlineMonth);
        if (deadlinePassed)
            return GoalPace.Overdue;

        var tolerance = Money.Round(targetAmount * GoalPaceConstants.ToleranceRatio);
        var delta = savedAmount - expectedSaved;

        if (delta > tolerance)
            return GoalPace.Ahead;

        if (delta < -tolerance)
            return GoalPace.Behind;

        return GoalPace.OnTrack;
    }
}
