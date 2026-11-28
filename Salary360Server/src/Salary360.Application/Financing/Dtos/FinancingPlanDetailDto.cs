using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Dtos;

public sealed record FinancingPlanDetailDto(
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
    IReadOnlyList<FinancingProposalSummaryDto> Proposals,
    IReadOnlyList<FinancingExtraPaymentDto> ExtraPayments,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
