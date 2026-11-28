using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Interfaces;
using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Services;

public sealed class FinancingInsightGenerator : IFinancingInsightGenerator
{
    private const int MaxInsights = 6;

    public IReadOnlyList<FinancingInsightDto> Generate(
        IReadOnlyList<SystemSimulationSummaryDto> systems,
        FinancingComparisonDto? comparison,
        IncomeCommitmentDto? incomeCommitment,
        decimal assetValue,
        decimal downPayment,
        decimal recommendedIncomeCommitmentPercent)
    {
        var insights = new List<FinancingInsightDto>(MaxInsights);

        if (comparison?.CheaperTotalCost == AmortizationSystem.Sac)
        {
            Add(insights, "sac_cheaper_total", ("difference", comparison.TotalCostDifference ?? 0m));
        }
        else if (comparison?.CheaperTotalCost == AmortizationSystem.Price)
        {
            Add(insights, "price_cheaper_total", ("difference", comparison.TotalCostDifference ?? 0m));
        }

        if (comparison?.LowerFirstInstallment == AmortizationSystem.Price)
            Add(insights, "price_lower_first_installment", ("difference", comparison.FirstInstallmentDifference ?? 0m));

        if (comparison?.SacCrossoverMonth is int month)
            Add(insights, "sac_crossover_month", ("month", month));

        if (incomeCommitment is { ExceedsRecommended: true, CommitmentPercent: not null })
        {
            Add(insights, "installment_above_limit",
                ("percent", incomeCommitment.CommitmentPercent.Value),
                ("limit", incomeCommitment.RecommendedLimitPercent));
        }

        var interestSaved = systems
            .Where(system => system.InterestSaved is > 0m)
            .Select(system => system.InterestSaved!.Value)
            .DefaultIfEmpty(0m)
            .Max();

        if (interestSaved > 0m)
            Add(insights, "extra_saves_interest", ("amount", interestSaved));

        if (assetValue > 0m)
        {
            var downPaymentPercent = Money.Round(downPayment / assetValue * 100m);
            if (downPaymentPercent < 20m)
                Add(insights, "down_payment_gap", ("percent", downPaymentPercent), ("suggested", 20m));
        }

        if (systems.Count > 1)
        {
            var best = systems.OrderBy(system => system.CetAnnual).First();
            var comparable = systems.Select(system => system.FinancedAmount).Distinct().Count() == 1
                && systems.Select(system => system.TermMonths).Distinct().Count() == 1;

            if (comparable)
                Add(insights, "best_proposal_by_cet", ("system", best.System.ToString()), ("cetAnnual", best.CetAnnual));
            else
                Add(insights, "proposals_not_comparable");
        }

        return insights.Take(MaxInsights).ToList();
    }

    private static void Add(
        List<FinancingInsightDto> insights,
        string code,
        params (string Key, object Value)[] parameters)
    {
        if (insights.Count >= MaxInsights || insights.Any(insight => insight.Code == code))
            return;

        insights.Add(new FinancingInsightDto(
            code,
            parameters.ToDictionary(pair => pair.Key, pair => pair.Value)));
    }
}
