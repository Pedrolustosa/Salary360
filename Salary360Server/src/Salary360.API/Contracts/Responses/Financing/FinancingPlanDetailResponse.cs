using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Responses.Financing;

public sealed record FinancingPlanDetailResponse(
    Guid Id,
    string Name,
    FinancedAssetType AssetType,
    decimal AssetValue,
    decimal DownPayment,
    int TermMonths,
    Guid? DownPaymentGoalId,
    string? Notes,
    FinancingPlanStatus Status,
    Guid? ContractedProposalId,
    int? FirstInstallmentYear,
    int? FirstInstallmentMonth,
    IReadOnlyList<FinancingProposalSummaryResponse> Proposals,
    IReadOnlyList<FinancingExtraPaymentResponse> ExtraPayments,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
