using Salary360.Application.Goals.Enums;

namespace Salary360.Application.Goals.Interfaces;

public interface IGoalPaceEvaluator
{
    decimal CalculateExpectedSaved(
        decimal initialAmount,
        decimal targetAmount,
        int startYear,
        int startMonth,
        int deadlineYear,
        int deadlineMonth,
        int currentYear,
        int currentMonth);

    GoalPace Evaluate(
        decimal savedAmount,
        decimal targetAmount,
        decimal expectedSaved,
        int currentYear,
        int currentMonth,
        int deadlineYear,
        int deadlineMonth);
}
