using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Responses.Financing;

public sealed record FinancingPlanListItemResponse(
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
