using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Interfaces;
using Salary360.Application.Goals;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Financing.Queries;

public sealed class GetFinancingOverviewQueryHandler(
    IContractedFinancingSnapshotReader snapshotReader,
    ICurrentUser currentUser,
    TimeProvider time) : IQueryHandler<GetFinancingOverviewQuery, FinancingOverviewDto>
{
    public async Task<FinancingOverviewDto> HandleAsync(
        GetFinancingOverviewQuery request, CancellationToken cancellationToken = default)
    {
        var (year, month) = GoalCompetence.Current(time);
        var snapshot = await snapshotReader.GetAsync(currentUser.GetUserId(), year, month, cancellationToken);
        return new FinancingOverviewDto(
            snapshot.TotalOutstandingBalance,
            snapshot.NextInstallmentsTotal,
            snapshot.PercentOfNetSalary,
            snapshot.NetSalary,
            snapshot.ContractedPlansCount);
    }
}
