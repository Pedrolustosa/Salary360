using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Services;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Financing;

public sealed class DownPaymentScenarioBuilderTests
{
    private readonly DownPaymentScenarioBuilder builder = new(
        new RateCalculator(),
        new AmortizationStrategyFactory(new RateCalculator()));

    [Fact]
    public void Build_RespectsMaxTwentyPoints()
    {
        var points = builder.Build(new DownPaymentScenarioRequestDto(
            100000m, 0m, 100m, 1m, 120, AmortizationSystem.Price, RateKind.Monthly, 1m, 0m, 0m));

        Assert.Equal(20, points.Count);
        Assert.True(points[0].DownPaymentPercent <= points[^1].DownPaymentPercent);
    }

    [Fact]
    public void HigherDownPayment_LowersFirstInstallment()
    {
        var points = builder.Build(new DownPaymentScenarioRequestDto(
            100000m, 10m, 30m, 10m, 120, AmortizationSystem.Price, RateKind.Monthly, 1m, 0m, 0m));

        Assert.True(points[0].FirstInstallment > points[^1].FirstInstallment);
    }
}
