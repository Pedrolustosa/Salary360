namespace Salary360.Application.Profile;

public sealed class ProfileIndicatorContext
{
    public required int EmergencyReserveMonths { get; init; }

    public required decimal TargetSavingsRatePercent { get; init; }

    public required decimal NeedsPercent { get; init; }

    public required decimal WantsPercent { get; init; }

    public required decimal FuturePercent { get; init; }

    public bool HasEmergencyGoal { get; init; }

    public decimal SavedEmergency { get; init; }

    public decimal? AverageMonthlyExpenses { get; init; }

    public decimal? NetAmount { get; init; }

    public bool HasAllocation { get; init; }

    public decimal PlannedReserve { get; init; }

    public decimal PlannedInvestment { get; init; }

    public bool HasExpenses { get; init; }

    public decimal NeedsSpent { get; init; }

    public decimal WantsSpent { get; init; }

    public IReadOnlyList<Guid> UnclassifiedCategoryIds { get; init; } = [];
}
