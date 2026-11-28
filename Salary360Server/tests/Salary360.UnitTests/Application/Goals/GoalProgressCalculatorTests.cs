using Salary360.Application.Goals.Services;

namespace Salary360.UnitTests.Application.Goals;

public sealed class GoalProgressCalculatorTests
{
    private readonly GoalProgressCalculator calculator = new();

    [Fact]
    public void CalculateSaved_AddsDepositsAndSubtractsWithdrawals()
        => Assert.Equal(1200m, calculator.CalculateSaved(1000m, 400m, 200m));

    [Fact]
    public void CalculateProgress_ReturnsRatio()
        => Assert.Equal(0.5m, calculator.CalculateProgress(500m, 1000m));

    [Fact]
    public void CalculateMonthsRemaining_IncludesBothEnds_MinimumOne()
    {
        Assert.Equal(1, calculator.CalculateMonthsRemaining(2024, 6, 2024, 6));
        Assert.Equal(3, calculator.CalculateMonthsRemaining(2024, 11, 2025, 1));
        Assert.Equal(1, calculator.CalculateMonthsRemaining(2025, 3, 2025, 1));
    }

    [Fact]
    public void CalculateRequiredPerMonth_UsesToEven_NeverNegative()
    {
        Assert.Equal(333.33m, calculator.CalculateRequiredPerMonth(1000m, 0m, 3));
        Assert.Equal(0m, calculator.CalculateRequiredPerMonth(1000m, 1200m, 3));
    }
}
