using Salary360.Application.Common;

namespace Salary360.Application.Goals;

public static class GoalCompetence
{
    public static (int Year, int Month) Current(TimeProvider time)
        => Competence.Current(time);

    public static int MonthsBetweenInclusive(int fromYear, int fromMonth, int toYear, int toMonth)
        => Competence.MonthsBetweenInclusive(fromYear, fromMonth, toYear, toMonth);

    public static bool IsFuture(int year, int month, TimeProvider time)
        => Competence.IsFuture(year, month, time);

    public static bool IsBefore(int year, int month, int otherYear, int otherMonth)
        => Competence.IsBefore(year, month, otherYear, otherMonth);
}
