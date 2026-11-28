using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Requests.Financing;

public sealed record UpdateFinancingPlanRequest(
    string Name,
    FinancedAssetType AssetType,
    decimal AssetValue,
    decimal DownPayment,
    int TermMonths,
    Guid? DownPaymentGoalId,
    string? Notes);
