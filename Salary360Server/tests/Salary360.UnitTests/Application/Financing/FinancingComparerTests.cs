using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Services;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Financing;

public sealed class FinancingComparerTests
{
    private readonly FinancingSimulator simulator = new(
        new RateCalculator(),
        new AmortizationScheduleBuilder(new AmortizationStrategyFactory(new RateCalculator())));

    private readonly FinancingComparer comparer = new();

    [Fact]
    public void Compare_SacVsPrice_FindsCheaperTotalAndLowerFirst()
    {
        var request = new FinancingSimulationRequestDto(
            100000m,
            0m,
            12,
            AmortizationSystem.Sac,
            RateKind.Monthly,
            1m,
            0m,
            0m,
            [],
            []);

        var sac = simulator.Simulate(request);
        var price = simulator.Simulate(request with { System = AmortizationSystem.Price });
        var comparison = comparer.Compare(sac, price);

        Assert.Equal(AmortizationSystem.Sac, comparison.CheaperTotalCost);
        Assert.Equal(AmortizationSystem.Price, comparison.LowerFirstInstallment);
        Assert.NotNull(comparison.SacCrossoverMonth);
        Assert.True(comparison.SacCrossoverMonth > 1);
    }
}
