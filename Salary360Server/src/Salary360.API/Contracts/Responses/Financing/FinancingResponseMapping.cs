using Salary360.Application.Financing.Dtos;

namespace Salary360.API.Contracts.Responses.Financing;

public static class FinancingResponseMapping
{
    public static AmortizationScheduleRowResponse ToResponse(this AmortizationScheduleRowDto dto)
        => new(
            dto.Number,
            dto.Year,
            dto.Month,
            dto.Amortization,
            dto.Interest,
            dto.Insurance,
            dto.Fee,
            dto.ExtraAmount,
            dto.TotalInstallment,
            dto.ClosingBalance);

    public static AmortizationScheduleResponse ToResponse(this AmortizationScheduleResultDto dto)
        => new(
            dto.Schedule.Select(row => row.ToResponse()).ToList(),
            dto.BaselineSchedule?.Select(row => row.ToResponse()).ToList(),
            dto.TotalInterest,
            dto.TotalInsurance,
            dto.TotalFees,
            dto.TotalPaid,
            dto.InterestSaved);

    public static SystemSimulationSummaryResponse ToResponse(this SystemSimulationSummaryDto dto)
        => new(
            dto.System,
            dto.FinancedAmount,
            dto.UpfrontCosts,
            dto.FirstInstallment,
            dto.LastInstallment,
            dto.TermMonths,
            dto.TotalInterest,
            dto.TotalInsurance,
            dto.TotalFees,
            dto.TotalPaid,
            dto.CetMonthly,
            dto.CetAnnual,
            dto.InterestSaved,
            dto.Schedule.ToResponse());

    public static FinancingComparisonResponse ToResponse(this FinancingComparisonDto dto)
        => new(
            dto.CheaperTotalCost,
            dto.LowerFirstInstallment,
            dto.SacCrossoverMonth,
            dto.TotalCostDifference,
            dto.FirstInstallmentDifference);

    public static FinancingInsightResponse ToResponse(this FinancingInsightDto dto)
        => new(dto.Code, dto.Params);

    public static IncomeCommitmentResponse ToResponse(this IncomeCommitmentDto dto)
        => new(
            dto.NetSalary,
            dto.FirstInstallment,
            dto.CommitmentPercent,
            dto.RecommendedLimitPercent,
            dto.ExceedsRecommended);

    public static SimulationResultResponse ToResponse(this SimulationResultDto dto)
        => new(
            dto.AssetValue,
            dto.DownPayment,
            dto.FinancedAmount,
            dto.UpfrontCosts,
            dto.Systems.Select(system => system.ToResponse()).ToList(),
            dto.Comparison?.ToResponse(),
            dto.Insights.Select(insight => insight.ToResponse()).ToList(),
            dto.IncomeCommitment?.ToResponse());

    public static FinancingAssetProfileResponse ToResponse(this FinancingAssetProfileDto dto)
        => new(dto.AssetType, dto.MaxTermMonths, dto.SuggestedCostKeys);

    public static IReadOnlyList<FinancingAssetProfileResponse> ToResponse(
        this IReadOnlyList<FinancingAssetProfileDto> dtos)
        => dtos.Select(dto => dto.ToResponse()).ToList();

    public static FinancingCostResponse ToResponse(this FinancingCostDto dto)
        => new(dto.Id, dto.Name, dto.Amount, dto.Financed, dto.CountsTowardCet);

    public static FinancingProposalSummaryResponse ToResponse(this FinancingProposalSummaryDto dto)
        => new(
            dto.Id,
            dto.Institution,
            dto.AmortizationSystem,
            dto.RateKind,
            dto.RatePercent,
            dto.InsurancePercentPerMonth,
            dto.MonthlyFee,
            dto.Notes,
            dto.Costs.Select(cost => cost.ToResponse()).ToList(),
            dto.FirstInstallment,
            dto.CetAnnual,
            dto.TotalCost);

    public static FinancingExtraPaymentResponse ToResponse(this FinancingExtraPaymentDto dto)
        => new(dto.Id, dto.Year, dto.Month, dto.Amount, dto.Effect, dto.CreatedAtUtc);

    public static FinancingPlanListItemResponse ToResponse(this FinancingPlanListItemDto dto)
        => new(
            dto.Id,
            dto.Name,
            dto.AssetType,
            dto.AssetValue,
            dto.DownPayment,
            dto.TermMonths,
            dto.Status,
            dto.ProposalCount,
            dto.ContractedProposalId,
            dto.DownPaymentGoalId,
            dto.UpdatedAtUtc);

    public static IReadOnlyList<FinancingPlanListItemResponse> ToResponse(
        this IReadOnlyList<FinancingPlanListItemDto> dtos)
        => dtos.Select(dto => dto.ToResponse()).ToList();

    public static FinancingPlanDetailResponse ToResponse(this FinancingPlanDetailDto dto)
        => new(
            dto.Id,
            dto.Name,
            dto.AssetType,
            dto.AssetValue,
            dto.DownPayment,
            dto.TermMonths,
            dto.DownPaymentGoalId,
            dto.Notes,
            dto.Status,
            dto.ContractedProposalId,
            dto.FirstInstallmentYear,
            dto.FirstInstallmentMonth,
            dto.Proposals.Select(proposal => proposal.ToResponse()).ToList(),
            dto.ExtraPayments.Select(extra => extra.ToResponse()).ToList(),
            dto.CreatedAtUtc,
            dto.UpdatedAtUtc);

    public static FinancingProposalRankingResponse ToResponse(this FinancingProposalRankingDto dto)
        => new(
            dto.ProposalId,
            dto.Institution,
            dto.AmortizationSystem,
            dto.FirstInstallment,
            dto.CetAnnual,
            dto.TotalCost,
            dto.RankByCet,
            dto.RankByTotalCost);

    public static DownPaymentScenarioPointResponse ToResponse(this DownPaymentScenarioPointDto dto)
        => new(dto.DownPaymentPercent, dto.DownPaymentAmount, dto.FinancedAmount, dto.FirstInstallment);

    public static FinancingPlanComparisonResponse ToResponse(this FinancingPlanComparisonDto dto)
        => new(
            dto.Rankings.Select(item => item.ToResponse()).ToList(),
            dto.CetDifferenceBestVsWorst,
            dto.TotalCostDifferenceBestVsWorst,
            dto.Insights.Select(insight => insight.ToResponse()).ToList(),
            dto.DownPaymentScenarios.Select(point => point.ToResponse()).ToList());

    public static DownPaymentFundingResponse ToResponse(this DownPaymentFundingDto dto)
        => new(
            dto.GoalId,
            dto.GoalName,
            dto.DownPayment,
            dto.SavedAmount,
            dto.Gap,
            dto.HasGoal,
            dto.Pace,
            dto.PaceCoversDeadline);

    public static FinancingStatusResponse ToResponse(this FinancingStatusDto dto)
        => new(
            dto.PaidInstallments,
            dto.RemainingInstallments,
            dto.OutstandingBalance,
            dto.NextInstallmentAmount,
            dto.NextInstallmentYear,
            dto.NextInstallmentMonth,
            dto.TotalPaid,
            dto.RemainingInterest,
            dto.EstimatedEndYear,
            dto.EstimatedEndMonth,
            dto.ExtrasInterestSaved);

    public static PagedFinancingScheduleResponse ToResponse(this PagedFinancingScheduleDto dto)
        => new(
            dto.Items.Select(row => row.ToResponse()).ToList(),
            dto.Total,
            dto.Page,
            dto.PageSize,
            dto.InterestSaved);

    public static SyncFinancingExpensesResponse ToResponse(this SyncFinancingExpensesResultDto dto)
        => new(dto.Created, dto.Updated, dto.Ignored);

    public static FinancingOverviewResponse ToResponse(this FinancingOverviewDto dto)
        => new(
            dto.TotalOutstandingBalance,
            dto.NextInstallmentsTotal,
            dto.PercentOfNetSalary,
            dto.NetSalary,
            dto.ContractedPlansCount);

    public static DeleteFinancingPlanResponse ToResponse(this DeleteFinancingPlanResultDto dto)
        => new(dto.Id, dto.UnlinkedExpenses);
}
