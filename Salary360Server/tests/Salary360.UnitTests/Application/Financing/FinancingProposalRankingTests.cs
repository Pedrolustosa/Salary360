using Salary360.Application.Financing;
using Salary360.Application.Financing.Services;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Financing;

public sealed class FinancingProposalRankingTests
{
    private readonly FinancingSimulator simulator = new(
        new RateCalculator(),
        new AmortizationScheduleBuilder(new AmortizationStrategyFactory(new RateCalculator())));

    [Fact]
    public void LowerRate_RanksBetterByCetAndTotalCost()
    {
        var plan = new FinancingPlan(
            Guid.NewGuid(), "Plan", FinancedAssetType.Property, 100000m, 0m, 12, null, null, DateTime.UtcNow);
        var cheap = plan.AddProposal(
            "Cheap", AmortizationSystem.Price, RateKind.Monthly, 0.5m, 0m, 0m, null, [], DateTime.UtcNow);
        var expensive = plan.AddProposal(
            "Expensive", AmortizationSystem.Price, RateKind.Monthly, 2m, 0m, 0m, null, [], DateTime.UtcNow);

        var cheapSummary = FinancingProposalSimulation.Simulate(simulator, plan, cheap);
        var expensiveSummary = FinancingProposalSimulation.Simulate(simulator, plan, expensive);

        Assert.True(cheapSummary.CetAnnual < expensiveSummary.CetAnnual);
        Assert.True(cheapSummary.TotalPaid < expensiveSummary.TotalPaid);
    }
}
