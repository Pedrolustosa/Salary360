using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Dtos;

public sealed record FinancingPlanListItemDto(
    Guid Id,
    string Name,
    FinancedAssetType AssetType,
    decimal AssetValue,
    decimal DownPayment,
    int TermMonths,
    FinancingPlanStatus Status,
    int ProposalCount,
    Guid? ContractedProposalId,
    Guid? DownPaymentGoalId,
    DateTime UpdatedAtUtc);
