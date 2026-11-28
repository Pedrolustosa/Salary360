using Salary360.Application.Common.Exceptions;
using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Interfaces;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Common;

namespace Salary360.Application.Financing.Queries;

public sealed class GetFinancingComparisonQueryHandler(
    IFinancingPlanRepository planRepository,
    IFinancingSimulator simulator,
    IDownPaymentScenarioBuilder scenarioBuilder,
    ICurrentUser currentUser) : IQueryHandler<GetFinancingComparisonQuery, FinancingPlanComparisonDto>
{
    public async Task<FinancingPlanComparisonDto> HandleAsync(
        GetFinancingComparisonQuery request, CancellationToken cancellationToken = default)
    {
        var plan = await planRepository.GetByIdForUserAsync(request.PlanId, currentUser.GetUserId(), cancellationToken)
            ?? throw new NotFoundException("FinancingPlan", request.PlanId, "plan_not_found");

        var simulated = plan.Proposals
            .Select(proposal =>
            {
                var summary = FinancingProposalSimulation.Simulate(simulator, plan, proposal);
                return (Proposal: proposal, Summary: summary);
            })
            .ToList();

        var byCet = simulated.OrderBy(item => item.Summary.CetAnnual).ThenBy(item => item.Proposal.Institution).ToList();
        var byTotal = simulated.OrderBy(item => item.Summary.TotalPaid).ThenBy(item => item.Proposal.Institution).ToList();

        var cetRank = byCet
            .Select((item, index) => (item.Proposal.Id, Rank: index + 1))
            .ToDictionary(item => item.Id, item => item.Rank);
        var totalRank = byTotal
            .Select((item, index) => (item.Proposal.Id, Rank: index + 1))
            .ToDictionary(item => item.Id, item => item.Rank);

        var rankings = simulated
            .Select(item => new FinancingProposalRankingDto(
                item.Proposal.Id,
                item.Proposal.Institution,
                item.Proposal.AmortizationSystem,
                item.Summary.FirstInstallment,
                item.Summary.CetAnnual,
                item.Summary.TotalPaid,
                cetRank[item.Proposal.Id],
                totalRank[item.Proposal.Id]))
            .OrderBy(item => item.RankByCet)
            .ToList();

        decimal? cetDiff = null;
        decimal? totalDiff = null;
        if (byCet.Count >= 2)
        {
            cetDiff = Money.Round(byCet[^1].Summary.CetAnnual - byCet[0].Summary.CetAnnual);
            totalDiff = Money.Round(byTotal[^1].Summary.TotalPaid - byTotal[0].Summary.TotalPaid);
        }

        var insights = new List<FinancingInsightDto>();
        if (byCet.Count > 0)
        {
            var best = byCet[0];
            insights.Add(new FinancingInsightDto(
                "best_proposal_by_cet",
                new Dictionary<string, object>
                {
                    ["institution"] = best.Proposal.Institution,
                    ["cetAnnual"] = best.Summary.CetAnnual
                }));
        }

        if (cetDiff is > 0m)
        {
            insights.Add(new FinancingInsightDto(
                "cet_spread",
                new Dictionary<string, object> { ["difference"] = cetDiff.Value }));
        }

        if (plan.AssetValue > 0m)
        {
            var downPaymentPercent = Money.Round(plan.DownPayment / plan.AssetValue * 100m);
            if (downPaymentPercent < 20m)
            {
                insights.Add(new FinancingInsightDto(
                    "down_payment_gap",
                    new Dictionary<string, object>
                    {
                        ["percent"] = downPaymentPercent,
                        ["suggested"] = 20m
                    }));
            }
        }

        IReadOnlyList<DownPaymentScenarioPointDto> scenarios = [];
        if (byCet.Count > 0)
        {
            var bestProposal = byCet[0].Proposal;
            scenarios = scenarioBuilder.Build(new DownPaymentScenarioRequestDto(
                plan.AssetValue,
                request.MinPercent,
                request.MaxPercent,
                request.StepPercent,
                plan.TermMonths,
                bestProposal.AmortizationSystem,
                bestProposal.RateKind,
                bestProposal.RatePercent,
                bestProposal.InsurancePercentPerMonth,
                bestProposal.MonthlyFee));
        }

        return new FinancingPlanComparisonDto(rankings, cetDiff, totalDiff, insights, scenarios);
    }
}
