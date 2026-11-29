using Salary360.Application.Financing.Services;
using Salary360.Application.Investments.Services;

namespace Salary360.UnitTests.Application.Investments;

public sealed class InvestmentProjectionCalculatorTests
{
    private readonly RateCalculator rateCalculator = new();
    private readonly InvestmentProjectionCalculator calculator;

    public InvestmentProjectionCalculatorTests()
        => calculator = new InvestmentProjectionCalculator(rateCalculator);

    [Fact]
    public void FutureValue_ZeroStart_OnePercentMonthly_TwelveMonths()
    {
        var annual = AnnualFromMonthly(0.01m);
        var value = calculator.FutureValue(0m, 100m, annual, 12);

        Assert.InRange(value, 1268.20m, 1268.30m);
    }

    [Fact]
    public void FutureValue_WithStart_AddsGrownPrincipal()
    {
        var annual = AnnualFromMonthly(0.01m);
        var withoutStart = calculator.FutureValue(0m, 100m, annual, 12);
        var withStart = calculator.FutureValue(1000m, 100m, annual, 12);
        var grownPrincipal = withStart - withoutStart;

        Assert.InRange(grownPrincipal, 1126.80m, 1126.90m);
    }

    [Fact]
    public void FutureValue_ZeroRate_IsLinear()
    {
        Assert.Equal(1600m, calculator.FutureValue(1000m, 100m, 0m, 6));
    }

    private decimal AnnualFromMonthly(decimal monthlyRate)
    {
        var growth = rateCalculator.Power(1m + monthlyRate, 12);
        return (growth - 1m) * 100m;
    }
}
