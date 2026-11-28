using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Interfaces;
using Salary360.Domain.Entities;

namespace Salary360.Application.Financing;

public static class FinancingProposalSimulation
{
    public static SystemSimulationSummaryDto Simulate(
        IFinancingSimulator simulator,
        FinancingPlan plan,
        FinancingProposal proposal,
        IReadOnlyList<FinancingExtraPaymentInputDto>? extras = null,
        int? firstInstallmentYear = null,
        int? firstInstallmentMonth = null)
    {
        var costs = proposal.Costs
            .Select(cost => new FinancingCostInputDto(cost.Name, cost.Amount, cost.Financed, cost.CountsTowardCet))
            .ToList();

        return simulator.Simulate(new FinancingSimulationRequestDto(
            plan.AssetValue,
            plan.DownPayment,
            plan.TermMonths,
            proposal.AmortizationSystem,
            proposal.RateKind,
            proposal.RatePercent,
            proposal.InsurancePercentPerMonth,
            proposal.MonthlyFee,
            costs,
            extras ?? [],
            firstInstallmentYear ?? plan.FirstInstallmentYear,
            firstInstallmentMonth ?? plan.FirstInstallmentMonth));
    }

    public static IReadOnlyList<FinancingExtraPaymentInputDto> ToExtraInputs(
        IEnumerable<FinancingExtraPayment> extras)
        => extras
            .Select(extra => new FinancingExtraPaymentInputDto(
                extra.Amount,
                extra.Effect,
                null,
                extra.Year,
                extra.Month))
            .ToList();
}
