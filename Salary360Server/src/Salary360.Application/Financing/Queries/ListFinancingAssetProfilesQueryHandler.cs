using Microsoft.Extensions.Options;
using Salary360.Application.Financing.Dtos;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Settings;
using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Queries;

public sealed class ListFinancingAssetProfilesQueryHandler(
    IOptions<FinancingSettings> financingOptions)
    : IQueryHandler<ListFinancingAssetProfilesQuery, IReadOnlyList<FinancingAssetProfileDto>>
{
    public Task<IReadOnlyList<FinancingAssetProfileDto>> HandleAsync(
        ListFinancingAssetProfilesQuery request,
        CancellationToken cancellationToken = default)
    {
        var settings = financingOptions.Value;
        IReadOnlyList<FinancingAssetProfileDto> profiles =
        [
            ToDto(FinancedAssetType.Property, settings.Property),
            ToDto(FinancedAssetType.Vehicle, settings.Vehicle),
            ToDto(FinancedAssetType.Other, settings.Other)
        ];

        return Task.FromResult(profiles);
    }

    private static FinancingAssetProfileDto ToDto(
        FinancedAssetType assetType,
        FinancingAssetTypeProfileSettings profile)
        => new(assetType, profile.MaxTermMonths, profile.SuggestedCostKeys);
}
