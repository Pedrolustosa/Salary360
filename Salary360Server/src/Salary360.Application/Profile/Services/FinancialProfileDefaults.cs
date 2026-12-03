using Salary360.Application.Profile.Dtos;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.Application.Profile.Services;

public sealed class FinancialProfileDefaults : Interfaces.IFinancialProfileDefaults
{
    public FinancialProfileDto Create()
        => new(
            true,
            FinancialProfile.DefaultEmergencyReserveMonths,
            FinancialProfile.DefaultSavingsRatePercent,
            AllocationModel.FiftyThirtyTwenty,
            FinancialProfile.FiftyNeedsPercent,
            FinancialProfile.FiftyWantsPercent,
            FinancialProfile.FiftyFuturePercent,
            FinancialProfile.DefaultPayday,
            FinancialProfile.DefaultHorizonMonths,
            null,
            false,
            FinancialProfile.DefaultDashboardMonthWindow,
            null,
            null,
            [],
            null);
}
