using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Dtos;

public sealed record FinancingAssetProfileDto(
    FinancedAssetType AssetType,
    int MaxTermMonths,
    IReadOnlyList<string> SuggestedCostKeys);
