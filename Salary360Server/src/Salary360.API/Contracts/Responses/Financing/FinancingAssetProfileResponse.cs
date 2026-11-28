using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Responses.Financing;

public sealed record FinancingAssetProfileResponse(
    FinancedAssetType AssetType,
    int MaxTermMonths,
    IReadOnlyList<string> SuggestedCostKeys);
