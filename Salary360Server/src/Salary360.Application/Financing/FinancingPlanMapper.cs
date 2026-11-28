using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Interfaces;
using Salary360.Domain.Entities;

namespace Salary360.Application.Financing;

public static class FinancingPlanMapper
{
    public static FinancingPlanListItemDto ToListItem(FinancingPlan plan)
        => new(
            plan.Id,
            plan.Name,
            plan.AssetType,
            plan.AssetValue,
            plan.DownPayment,
            plan.TermMonths,
            plan.Status,
            plan.Proposals.Count,
            plan.ContractedProposalId,
            plan.DownPaymentGoalId,
            plan.UpdatedAtUtc);

    public static FinancingPlanDetailDto ToDetail(FinancingPlan plan, IFinancingSimulator simulator)
    {
        var proposals = plan.Proposals
            .OrderBy(proposal => proposal.Institution)
            .Select(proposal => ToProposalSummary(plan, proposal, simulator))
            .ToList();

        var extras = plan.ExtraPayments
            .OrderBy(extra => extra.Year)
            .ThenBy(extra => extra.Month)
            .Select(ToExtra)
            .ToList();

        return new FinancingPlanDetailDto(
            plan.Id,
            plan.Name,
            plan.AssetType,
            plan.AssetValue,
            plan.DownPayment,
            plan.TermMonths,
            plan.DownPaymentGoalId,
            plan.Notes,
            plan.Status,
            plan.ContractedProposalId,
            plan.FirstInstallmentYear,
            plan.FirstInstallmentMonth,
            proposals,
            extras,
            plan.CreatedAtUtc,
            plan.UpdatedAtUtc);
    }

    public static FinancingProposalSummaryDto ToProposalSummary(
        FinancingPlan plan,
        FinancingProposal proposal,
        IFinancingSimulator simulator)
    {
        var summary = FinancingProposalSimulation.Simulate(simulator, plan, proposal);
        return new FinancingProposalSummaryDto(
            proposal.Id,
            proposal.Institution,
            proposal.AmortizationSystem,
            proposal.RateKind,
            proposal.RatePercent,
            proposal.InsurancePercentPerMonth,
            proposal.MonthlyFee,
            proposal.Notes,
            proposal.Costs.Select(cost => new FinancingCostDto(
                cost.Id,
                cost.Name,
                cost.Amount,
                cost.Financed,
                cost.CountsTowardCet)).ToList(),
            summary.FirstInstallment,
            summary.CetAnnual,
            summary.TotalPaid);
    }

    public static FinancingExtraPaymentDto ToExtra(FinancingExtraPayment extra)
        => new(extra.Id, extra.Year, extra.Month, extra.Amount, extra.Effect, extra.CreatedAtUtc);
}
