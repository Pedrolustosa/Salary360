using Salary360.Application.Investments.Services;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Investments;

public sealed class InvestmentPositionCalculatorTests
{
    private readonly InvestmentPositionCalculator calculator = new();

    [Fact]
    public void NetInvested_AndCurrentValue_WithAndWithoutValuation()
    {
        var investment = CreateInvestment();
        investment.AddMovement(MovementKind.Contribution, 1000m, 2024, 1, null, DateTime.UtcNow);
        investment.AddMovement(MovementKind.Withdrawal, 200m, 2024, 2, null, DateTime.UtcNow);

        Assert.Equal(800m, calculator.NetInvested(investment));

        var estimated = calculator.CurrentValue(investment);
        Assert.Equal(800m, estimated.Value);
        Assert.True(estimated.IsEstimatedFromCost);

        investment.SetValuation(2024, 3, 950m, DateTime.UtcNow);
        var valued = calculator.CurrentValue(investment);
        Assert.Equal(950m, valued.Value);
        Assert.False(valued.IsEstimatedFromCost);
        Assert.Equal(2024, valued.AsOfYear);
        Assert.Equal(3, valued.AsOfMonth);
    }

    [Fact]
    public void Result_AndAccumulatedReturn_NullWhenNetNonPositive()
    {
        Assert.Equal(150m, calculator.Result(950m, 800m));
        Assert.Equal(18.75m, calculator.AccumulatedReturnPercent(950m, 800m));
        Assert.Null(calculator.AccumulatedReturnPercent(100m, 0m));
        Assert.Null(calculator.AccumulatedReturnPercent(100m, -10m));
    }

    private static Investment CreateInvestment()
        => new(
            Guid.NewGuid(),
            "Test",
            InvestmentType.Stocks,
            null,
            CategoryColor.Blue,
            CategoryIcon.Sparkles,
            null,
            DateTime.UtcNow);
}
