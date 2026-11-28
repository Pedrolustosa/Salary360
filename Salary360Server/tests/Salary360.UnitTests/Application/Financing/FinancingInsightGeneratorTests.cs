using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Services;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Financing;

public sealed class FinancingInsightGeneratorTests
{
    private readonly FinancingInsightGenerator generator = new();
    private readonly FinancingSimulator simulator = new(
        new RateCalculator(),
        new AmortizationScheduleBuilder(new AmortizationStrategyFactory(new RateCalculator())));

    [Fact]
    public void Generate_IncludesDownPaymentGap_WhenBelowTwentyPercent()
    {
        var request = new FinancingSimulationRequestDto(
            100000m, 5000m, 12, AmortizationSystem.Price, RateKind.Monthly, 1m, 0m, 0m, [], []);
        var summary = simulator.Simulate(request);
        var insights = generator.Generate([summary], null, null, 100000m, 5000m, 30m);

        Assert.Contains(insights, insight => insight.Code == "down_payment_gap");
    }

    [Fact]
    public void Generate_IncludesSacCheaper_WhenApplicable()
    {
        var baseRequest = new FinancingSimulationRequestDto(
            100000m, 0m, 12, AmortizationSystem.Sac, RateKind.Monthly, 1m, 0m, 0m, [], []);
        var sac = simulator.Simulate(baseRequest);
        var price = simulator.Simulate(baseRequest with { System = AmortizationSystem.Price });
        var comparison = new FinancingComparer().Compare(sac, price);
        var insights = generator.Generate([sac, price], comparison, null, 100000m, 0m, 30m);

        Assert.Contains(insights, insight => insight.Code is "sac_cheaper_total" or "price_cheaper_total");
    }
}
