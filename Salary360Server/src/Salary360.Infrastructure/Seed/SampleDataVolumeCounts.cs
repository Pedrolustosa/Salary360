using Salary360.Infrastructure.Enums;

namespace Salary360.Infrastructure.Seed;

public static class SampleDataVolumeCounts
{
    public static SampleDataVolume Parse(string? volume)
    {
        if (string.Equals(volume, "small", StringComparison.OrdinalIgnoreCase)
            || string.Equals(volume, "pequeno", StringComparison.OrdinalIgnoreCase))
            return SampleDataVolume.Small;

        if (string.Equals(volume, "large", StringComparison.OrdinalIgnoreCase)
            || string.Equals(volume, "grande", StringComparison.OrdinalIgnoreCase))
            return SampleDataVolume.Large;

        return SampleDataVolume.Medium;
    }

    public static int UserRecordCount(SampleDataVolume volume, DateOnly current)
        => volume switch
        {
            SampleDataVolume.Small => 12,
            SampleDataVolume.Large => SampleHistory.MonthsThrough(current),
            _ => SampleHistory.MonthsThrough(current)
        };

    public static int AdminRecordCount(SampleDataVolume volume, DateOnly current)
        => volume switch
        {
            SampleDataVolume.Small => 6,
            SampleDataVolume.Large => SampleHistory.MonthsThrough(current, SampleHistory.AdminAnchor),
            _ => SampleHistory.MonthsThrough(current, SampleHistory.AdminAnchor)
        };

    public static int UserExpenseMonthCount(SampleDataVolume volume, DateOnly current)
        => UserRecordCount(volume, current);

    public static int AdminExpenseMonthCount(SampleDataVolume volume, DateOnly current)
        => AdminRecordCount(volume, current);

    public static int UserAllocationMonthCount(SampleDataVolume volume, DateOnly current)
        => UserRecordCount(volume, current);

    public static int AdminAllocationMonthCount(SampleDataVolume volume, DateOnly current)
        => volume switch
        {
            SampleDataVolume.Small => 1,
            _ => Math.Min(24, AdminRecordCount(volume, current))
        };
}
