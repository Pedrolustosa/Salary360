using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Application.Investments.Dtos;
using Salary360.Application.Investments.Interfaces;

namespace Salary360.Application.Investments.Queries;

public sealed class GetPortfolioSeriesQueryHandler(
    IInvestmentRepository investmentRepository,
    IPortfolioSeriesBuilder seriesBuilder,
    ICurrentUser currentUser) : IQueryHandler<GetPortfolioSeriesQuery, IReadOnlyList<PortfolioSeriesPointDto>>
{
    public async Task<IReadOnlyList<PortfolioSeriesPointDto>> HandleAsync(
        GetPortfolioSeriesQuery request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var investments = await investmentRepository.ListForPortfolioAsync(userId, false, cancellationToken);
        return seriesBuilder.Build(investments, request.FromYear, request.FromMonth, request.ToYear, request.ToMonth);
    }
}
