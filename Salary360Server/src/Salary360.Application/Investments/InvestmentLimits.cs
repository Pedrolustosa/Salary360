namespace Salary360.Application.Investments;

public static class InvestmentLimits
{
    public const int MaxPageSize = 50;
    public const int MaxSeriesMonths = 120;
    public const int MaxHorizonMonths = 360;
    public const int ContributionStreakMinimumMonths = 3;
    public const int ContributionStreakLookbackMonths = 24;
    public const int AverageContributionMonths = 3;
    public const decimal MinAnnualRatePercent = -100m;
    public const decimal MaxAnnualRatePercent = 1000m;
    public const decimal ProjectionValueCap = 999_999_999_999_999m;
}
