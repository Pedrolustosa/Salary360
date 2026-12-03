using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Profile.Dtos;
using Salary360.Domain.Enums;

namespace Salary360.Application.Profile.Commands;

public sealed record UpsertFinancialProfileCommand(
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
    IReadOnlyList<CategoryBudgetGroupInput> CategoryGroups) : ICommand<FinancialProfileDto>;
