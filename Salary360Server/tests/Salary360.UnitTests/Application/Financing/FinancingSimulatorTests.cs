using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Services;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Financing;

public sealed class FinancingSimulatorTests
{
    private readonly FinancingSimulator simulator = new(
        new RateCalculator(),
        new AmortizationScheduleBuilder(new AmortizationStrategyFactory(new RateCalculator())));

    [Fact]
    public void Simulate_WithoutCosts_CetMonthlyApproximatesRate()
    {
        var result = simulator.Simulate(new FinancingSimulationRequestDto(
            100000m,
            0m,
            12,
            AmortizationSystem.Price,
            RateKind.Monthly,
            1m,
            0m,
            0m,
            [],
            []));

        Assert.True(Math.Abs(result.CetMonthly - 0.01m) < 0.0001m);
    }

    [Fact]
    public void Simulate_WithCetUpfrontCosts_CetExceedsRate()
    {
        var result = simulator.Simulate(new FinancingSimulationRequestDto(
            100000m,
            0m,
            12,
            AmortizationSystem.Price,
            RateKind.Monthly,
            1m,
            0m,
            0m,
            [new FinancingCostInputDto("appraisal", 2000m, Financed: false, CountsTowardCet: true)],
            []));

        Assert.True(result.CetMonthly > 0.01m);
        Assert.Equal(2000m, result.UpfrontCosts);
        Assert.Equal(100000m, result.FinancedAmount);
    }

    [Fact]
    public void Simulate_FinancedCosts_IncreasePrincipal()
    {
        var result = simulator.Simulate(new FinancingSimulationRequestDto(
            100000m,
            10000m,
            12,
            AmortizationSystem.Sac,
            RateKind.Monthly,
            1m,
            0m,
            0m,
            [new FinancingCostInputDto("itbi", 3000m, Financed: true, CountsTowardCet: false)],
            []));

        Assert.Equal(93000m, result.FinancedAmount);
    }
}
