using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;
using Salary360.Domain.Enums;

namespace Salary360.Application.Settings;

public sealed class FinancingSettings
{
    public const string SectionName = "Financing";

    [Required, ValidateObjectMembers]
    public FinancingAssetTypeProfileSettings Property { get; init; } = new()
    {
        MaxTermMonths = 480,
        SuggestedCostKeys = ["itbi", "registry", "appraisal", "insurance_fee"]
    };

    [Required, ValidateObjectMembers]
    public FinancingAssetTypeProfileSettings Vehicle { get; init; } = new()
    {
        MaxTermMonths = 84,
        SuggestedCostKeys = ["iof", "registration_fee", "lien"]
    };

    [Required, ValidateObjectMembers]
    public FinancingAssetTypeProfileSettings Other { get; init; } = new()
    {
        MaxTermMonths = 120,
        SuggestedCostKeys = []
    };

    [Range(1, 1000)]
    public int MaxPlansPerUser { get; init; } = 50;

    [Range(1, 100)]
    public int MaxProposalsPerPlan { get; init; } = 10;

    [Range(1, 100)]
    public int MaxCostsPerProposal { get; init; } = 20;

    [Range(1, 100)]
    public int MaxExtraEventsPerSimulation { get; init; } = 12;

    [Range(1, 1000)]
    public int MaxExtraPaymentsPerPlan { get; init; } = 120;

    [Range(0.01, 100)]
    public decimal MaxMonthlyRatePercent { get; init; } = 20;

    [Range(0.01, 1000)]
    public decimal MaxAnnualRatePercent { get; init; } = 400;

    [Range(0, 100)]
    public decimal MaxInsurancePercentPerMonth { get; init; } = 5;

    [Range(1, 100)]
    public decimal RecommendedIncomeCommitmentPercent { get; init; } = 30;

    [Range(1, 100)]
    public int MaxScenarioPoints { get; init; } = 20;

    public FinancingAssetTypeProfileSettings GetProfile(FinancedAssetType assetType)
        => assetType switch
        {
            FinancedAssetType.Property => Property,
            FinancedAssetType.Vehicle => Vehicle,
            FinancedAssetType.Other => Other,
            _ => Other
        };
}
