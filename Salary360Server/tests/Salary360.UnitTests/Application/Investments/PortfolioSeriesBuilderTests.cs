using Salary360.Application.Investments.Services;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Investments;

public sealed class PortfolioSeriesBuilderTests
{
    private readonly PortfolioSeriesBuilder builder = new();

    [Fact]
    public void Build_UsesCostWhenValuationMissing()
    {
        var investment = new Investment(
            Guid.NewGuid(), "Estimated", InvestmentType.Pension, null,
            CategoryColor.Amber, CategoryIcon.Heart, null, DateTime.UtcNow);
        investment.AddMovement(MovementKind.Contribution, 100m, 2024, 1, null, DateTime.UtcNow);
        investment.AddMovement(MovementKind.Contribution, 100m, 2024, 2, null, DateTime.UtcNow);

        var points = builder.Build([investment], 2024, 1, 2024, 2);

        Assert.Equal(2, points.Count);
        Assert.Equal(100m, points[0].CurrentValue);
        Assert.True(points[0].IsEstimatedFromCost);
        Assert.Equal(200m, points[1].NetInvested);
        Assert.True(points[1].IsEstimatedFromCost);
    }

    [Fact]
    public void ContributionStreak_CountsTrailingMonths()
    {
        var investment = new Investment(
            Guid.NewGuid(), "Streak", InvestmentType.Stocks, null,
            CategoryColor.Violet, CategoryIcon.Sparkles, null, DateTime.UtcNow);
        investment.AddMovement(MovementKind.Contribution, 50m, 2024, 1, null, DateTime.UtcNow);
        investment.AddMovement(MovementKind.Contribution, 50m, 2024, 2, null, DateTime.UtcNow);
        investment.AddMovement(MovementKind.Contribution, 50m, 2024, 3, null, DateTime.UtcNow);

        Assert.Equal(3, builder.ContributionStreak([investment], 2024, 3));
        Assert.Equal(0, builder.ContributionStreak([investment], 2024, 5));
    }
}
