using Salary360.Application.Investments.Services;

namespace Salary360.UnitTests.Application.Investments;

public sealed class InvestmentReturnCalculatorTests
{
    private readonly InvestmentReturnCalculator calculator = new();

    [Fact]
    public void ModifiedDietz_ReferenceCase_ReturnsOnePointNinePercentRatio()
    {
        var ratio = calculator.ModifiedDietz(1000m, 1120m, 100m);

        Assert.NotNull(ratio);
        Assert.Equal(0.0190476190476190476190476190m, ratio.Value);
        Assert.Equal(1.90m, Math.Round(ratio.Value * 100m, 2, MidpointRounding.ToEven));
    }

    [Fact]
    public void ModifiedDietz_NonPositiveDenominator_ReturnsNull()
    {
        Assert.Null(calculator.ModifiedDietz(0m, 100m, 0m));
        Assert.Null(calculator.ModifiedDietz(50m, 10m, -200m));
    }
}
