using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.Application.Goals;

public static class GoalValidation
{
    public static bool IsValidType(GoalType type) => Enum.IsDefined(type);

    public static bool IsValidKind(ContributionKind kind) => Enum.IsDefined(kind);

    public static bool IsValidColor(CategoryColor color) => Enum.IsDefined(color);

    public static bool IsValidIcon(CategoryIcon icon) => Enum.IsDefined(icon);

    public static bool IsDeadlineWithinLimit(int deadlineYear, int deadlineMonth, TimeProvider time)
    {
        if (deadlineYear is < 1900 or > 2100 || deadlineMonth is < 1 or > 12)
            return true;

        var (currentYear, currentMonth) = GoalCompetence.Current(time);
        var months = GoalCompetence.MonthsBetweenInclusive(
            currentYear, currentMonth, deadlineYear, deadlineMonth);
        return months <= Goal.MaxDeadlineMonthsAhead;
    }

    public static bool IsDeadlineNotInPast(int deadlineYear, int deadlineMonth, TimeProvider time)
    {
        if (deadlineYear is < 1900 or > 2100 || deadlineMonth is < 1 or > 12)
            return true;

        var (currentYear, currentMonth) = GoalCompetence.Current(time);
        return !GoalCompetence.IsBefore(deadlineYear, deadlineMonth, currentYear, currentMonth);
    }
}
