using Salary360.Application.Common.Exceptions;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Application.Investments.Dtos;

namespace Salary360.Application.Investments.Queries;

public sealed class ListInvestmentValuationsQueryHandler(
    IInvestmentRepository investmentRepository,
    ICurrentUser currentUser) : IQueryHandler<ListInvestmentValuationsQuery, PagedInvestmentValuationsDto>
{
    public async Task<PagedInvestmentValuationsDto> HandleAsync(
        ListInvestmentValuationsQuery request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var investment = await investmentRepository.GetByIdForUserAsync(request.InvestmentId, userId, cancellationToken)
            ?? throw new NotFoundException("Investment", request.InvestmentId, "investment_not_found");

        var ordered = investment.Valuations
            .OrderByDescending(valuation => valuation.Year)
            .ThenByDescending(valuation => valuation.Month)
            .ToList();

        var total = ordered.Count;
        var items = ordered
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(InvestmentMetricsBuilder.ToValuationDto)
            .ToList();

        return new PagedInvestmentValuationsDto(items, request.Page, request.PageSize, total);
    }
}
