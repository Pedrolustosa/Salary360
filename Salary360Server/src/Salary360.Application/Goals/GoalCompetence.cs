namespace Salary360.Application.Goals;

public static class GoalCompetence
{
    public static (int Year, int Month) Current(TimeProvider time)
    {
        var now = time.GetUtcNow();
        return (now.Year, now.Month);
    }

    public static int MonthsBetweenInclusive(int fromYear, int fromMonth, int toYear, int toMonth)
        => (toYear - fromYear) * 12 + (toMonth - fromMonth) + 1;

    public static bool IsFuture(int year, int month, TimeProvider time)
    {
        var (currentYear, currentMonth) = Current(time);
        return year > currentYear || (year == currentYear && month > currentMonth);
    }

    public static bool IsBefore(int year, int month, int otherYear, int otherMonth)
        => year < otherYear || (year == otherYear && month < otherMonth);
}
