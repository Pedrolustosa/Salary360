using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Investments.Interfaces;

namespace Salary360.Application.Dashboard.Queries;

public sealed class GetDashboardInvestmentsQueryHandler(
    IPortfolioOverviewReader portfolioReader,
    ICurrentUser currentUser) : IQueryHandler<GetDashboardInvestmentsQuery, DashboardInvestmentsDto>
{
    public async Task<DashboardInvestmentsDto> HandleAsync(
        GetDashboardInvestmentsQuery request, CancellationToken cancellationToken = default)
    {
        var portfolio = await portfolioReader.GetAsync(currentUser.GetUserId(), cancellationToken);
        return new DashboardInvestmentsDto(
            portfolio.TotalCurrentValue,
            portfolio.TotalNetInvested,
            portfolio.TotalResult,
            portfolio.ReturnPercent,
            portfolio.IsEstimatedFromCost,
            portfolio.ByClass);
    }
}