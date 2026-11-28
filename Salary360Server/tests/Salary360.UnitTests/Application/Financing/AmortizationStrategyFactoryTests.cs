using Salary360.Application.Financing.Services;
using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Financing;

public sealed class AmortizationStrategyFactoryTests
{
    private readonly AmortizationStrategyFactory factory = new(new RateCalculator());

    [Fact]
    public void Get_ReturnsSacAndPriceStrategies()
    {
        Assert.IsType<SacAmortizationStrategy>(factory.Get(AmortizationSystem.Sac));
        Assert.IsType<PriceAmortizationStrategy>(factory.Get(AmortizationSystem.Price));
    }

    [Fact]
    public void Get_InvalidSystem_Throws()
    {
        var exception = Assert.Throws<DomainException>(() => factory.Get((AmortizationSystem)99));
        Assert.Equal("invalid_system", exception.Code);
    }
}
