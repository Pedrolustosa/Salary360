using Salary360.Application.Profile.Dtos;

namespace Salary360.API.Contracts.Responses.Profile;

public static class ProfileResponseMapping
{
    public static FinancialProfileResponse ToResponse(this FinancialProfileDto dto)
        => new(
            dto.IsDefault,
            dto.EmergencyReserveMonths,
            dto.TargetSavingsRatePercent,
            dto.AllocationModel,
            dto.NeedsPercent,
            dto.WantsPercent,
            dto.FuturePercent,
            dto.SalaryPayday,
            dto.DefaultSimulatorHorizonMonths,
            dto.DefaultInvestmentAnnualRatePercent,
            dto.PrivacyMode,
            dto.DefaultDashboardMonths,
            dto.Notes,
            dto.EmergencyGoalId,
            dto.CategoryGroups.Select(group => new CategoryBudgetGroupResponse(group.CategoryId, group.Group)).ToList(),
            dto.UpdatedAtUtc);

    public static ProfileIndicatorsResponse ToResponse(this ProfileIndicatorsDto dto)
        => new(
            dto.Year,
            dto.Month,
            dto.IsDefault,
            dto.EmergencyReserve?.ToResponse(),
            dto.SavingsRate?.ToResponse(),
            dto.BudgetAdherence?.ToResponse(),
            dto.OmittedIndicators);

    private static LevelIndicatorResponse ToResponse(this LevelIndicatorDto dto)
        => new(dto.State, dto.Actual, dto.Target, dto.Status);

    private static AdherenceResponse ToResponse(this AdherenceDto dto)
        => new(
            dto.State,
            dto.Groups.Select(group => new GroupAdherenceResponse(
                group.Group,
                group.TargetPercent,
                group.ActualPercent,
                group.DifferencePoints,
                group.Status)).ToList(),
            dto.UnclassifiedCategoryIds);
}
