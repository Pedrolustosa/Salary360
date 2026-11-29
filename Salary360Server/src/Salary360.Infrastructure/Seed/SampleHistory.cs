namespace Salary360.Infrastructure.Seed;

public static class SampleHistory
{
    public static readonly DateOnly Anchor = new(2010, 1, 1);
    public static readonly DateOnly AdminAnchor = new(2018, 1, 1);

    public static int MonthsInclusive(DateOnly start, DateOnly end)
    {
        if (end < start)
            return 0;

        return (end.Year - start.Year) * 12 + (end.Month - start.Month) + 1;
    }

    public static int MonthsThrough(DateOnly current, DateOnly? from = null)
    {
        var start = from ?? Anchor;
        if (start > current)
            return 1;

        return MonthsInclusive(start, current);
    }

    public static DateOnly ClampStart(int year, int month, DateOnly current)
    {
        var start = new DateOnly(year, month, 1);
        if (start < Anchor)
            start = Anchor;
        return start > current ? current : start;
    }

    public static IEnumerable<DateOnly> Competences(DateOnly start, DateOnly end)
    {
        if (end < start)
            yield break;

        for (var cursor = start; cursor <= end; cursor = cursor.AddMonths(1))
            yield return cursor;
    }
}
