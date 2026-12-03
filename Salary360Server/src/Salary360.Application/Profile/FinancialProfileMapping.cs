using Salary360.Application.Profile.Dtos;
using Salary360.Domain.Entities;

namespace Salary360.Application.Profile;

public static class FinancialProfileMapping
{
    public static FinancialProfileDto ToDto(this FinancialProfile profile, IReadOnlyList<CategoryBudgetGroup> groups)
        => new(
            false,
            profile.EmergencyReserveMonths,
            profile.TargetSavingsRatePercent,
            profile.AllocationModel,
            profile.NeedsPercent,
            profile.WantsPercent,
            profile.FuturePercent,
            profile.SalaryPayday,
            profile.DefaultSimulatorHorizonMonths,
            profile.DefaultInvestmentAnnualRatePercent,
            profile.PrivacyMode,
            profile.DefaultDashboardMonths,
            profile.Notes,
            profile.EmergencyGoalId,
            groups.Select(group => new CategoryBudgetGroupDto(group.CategoryId, group.Group)).ToList(),
            DateTime.SpecifyKind(profile.UpdatedAtUtc, DateTimeKind.Utc));
}
