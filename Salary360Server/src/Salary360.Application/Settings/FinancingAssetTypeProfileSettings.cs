using System.ComponentModel.DataAnnotations;

namespace Salary360.Application.Settings;

public sealed class FinancingAssetTypeProfileSettings
{
    [Range(1, 480)]
    public int MaxTermMonths { get; init; } = 120;

    public List<string> SuggestedCostKeys { get; init; } = [];
}
