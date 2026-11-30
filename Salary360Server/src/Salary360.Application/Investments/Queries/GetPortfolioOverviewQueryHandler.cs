using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Investments.Dtos;
using Salary360.Application.Investments.Interfaces;

namespace Salary360.Application.Investments.Queries;

public sealed class GetPortfolioOverviewQueryHandler(
    IPortfolioOverviewReader reader,
    ICurrentUser currentUser) : IQueryHandler<GetPortfolioOverviewQuery, PortfolioOverviewDto>
{
    public Task<PortfolioOverviewDto> HandleAsync(
        GetPortfolioOverviewQuery request, CancellationToken cancellationToken = default)
        => reader.GetAsync(currentUser.GetUserId(), cancellationToken);
}