using Salary360.Domain.Enums;

namespace Salary360.Application.Profile.Dtos;

public sealed record FinancialProfileDto(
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
    IReadOnlyList<CategoryBudgetGroupDto> CategoryGroups,
    DateTime? UpdatedAtUtc);
