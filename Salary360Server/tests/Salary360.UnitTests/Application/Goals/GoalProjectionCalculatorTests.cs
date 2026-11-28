using Salary360.Application.Goals.Services;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Goals;

public sealed class GoalProjectionCalculatorTests
{
    private readonly GoalProjectionCalculator calculator = new();

    [Fact]
    public void Calculate_WithPositiveAverage_ProjectsAhead()
    {
        var result = calculator.Calculate(
            100m,
            1000m,
            2024,
            6,
            [
                (2024, 4, ContributionKind.Deposit, 300m),
                (2024, 5, ContributionKind.Deposit, 300m),
                (2024, 6, ContributionKind.Deposit, 300m)
            ]);

        Assert.True(result.HasProjection);
        Assert.Equal(300m, result.AverageNetContribution);
        Assert.Equal(2024, result.EstimatedYear);
        Assert.Equal(9, result.EstimatedMonth);
    }

    [Fact]
    public void Calculate_WithZeroOrNegativeAverage_HasNoProjection()
    {
        var zero = calculator.Calculate(100m, 1000m, 2024, 6, []);
        Assert.False(zero.HasProjection);

        var negative = calculator.Calculate(
            100m,
            1000m,
            2024,
            6,
            [(2024, 5, ContributionKind.Withdrawal, 50m)]);
        Assert.False(negative.HasProjection);
    }

    [Fact]
    public void Calculate_UsesFewerThanThreeMonthsWhenAvailable()
    {
        var result = calculator.Calculate(
            0m,
            500m,
            2024,
            6,
            [(2024, 6, ContributionKind.Deposit, 250m)]);

        Assert.True(result.HasProjection);
        Assert.Equal(250m, result.AverageNetContribution);
        Assert.Equal(2024, result.EstimatedYear);
        Assert.Equal(8, result.EstimatedMonth);
    }
}
