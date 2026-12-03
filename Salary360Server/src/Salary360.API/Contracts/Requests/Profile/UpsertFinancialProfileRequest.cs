using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Requests.Profile;

public sealed record UpsertFinancialProfileRequest(
    int EmergencyReserveMonths,
    decimal TargetSavingsRatePercent,
    AllocationModel AllocationModel,
    decimal? NeedsPercent,
    decimal? WantsPercent,
    decimal? FuturePercent,
    int SalaryPayday,
    int DefaultSimulatorHorizonMonths,
    decimal? DefaultInvestmentAnnualRatePercent,
    bool PrivacyMode,
    int DefaultDashboardMonths,
    string? Notes,
    Guid? EmergencyGoalId,
    IReadOnlyList<CategoryBudgetGroupRequest> CategoryGroups);
