using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Responses.Profile;

public sealed record FinancialProfileResponse(
    bool IsDefault,
    int EmergencyReserveMonths,
    decimal TargetSavingsRatePercent,
    AllocationModel AllocationModel,
    decimal NeedsPercent,
    decimal WantsPercent,
    decimal FuturePercent,
    int SalaryPayday,
    int DefaultSimulatorHorizonMonths,
    decimal? DefaultInvestmentAnnualRatePercent,
    bool PrivacyMode,
    int DefaultDashboardMonths,
    string? Notes,
    Guid? EmergencyGoalId,
    IReadOnlyList<CategoryBudgetGroupResponse> CategoryGroups,
    DateTime? UpdatedAtUtc);
