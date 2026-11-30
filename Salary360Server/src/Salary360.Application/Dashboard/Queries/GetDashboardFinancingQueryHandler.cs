using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Financing.Interfaces;
using Salary360.Application.Goals;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Dashboard.Queries;

public sealed class GetDashboardFinancingQueryHandler(
    IContractedFinancingSnapshotReader snapshotReader,
    ICurrentUser currentUser,
    TimeProvider time) : IQueryHandler<GetDashboardFinancingQuery, DashboardFinancingDto>
{
    public async Task<DashboardFinancingDto> HandleAsync(
        GetDashboardFinancingQuery request, CancellationToken cancellationToken = default)
    {
        var (year, month) = GoalCompetence.Current(time);
        var snapshot = await snapshotReader.GetAsync(currentUser.GetUserId(), year, month, cancellationToken);
        var plans = snapshot.Plans
            .Select(plan => new DashboardFinancingPlanItemDto(
                plan.PlanId,
                plan.Name,
                plan.OutstandingBalance,
                plan.CurrentMonthInstallment,
                plan.NextInstallmentYear,
                plan.NextInstallmentMonth,
                plan.PercentOfNet))
            .ToList();

        return new DashboardFinancingDto(
            snapshot.TotalOutstandingBalance,
            snapshot.NextInstallmentsTotal,
            snapshot.PercentOfNetSalary,
            plans);
    }
}