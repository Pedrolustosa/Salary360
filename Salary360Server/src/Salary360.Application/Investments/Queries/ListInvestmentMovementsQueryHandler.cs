using Salary360.Application.Common.Exceptions;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Application.Investments.Dtos;

namespace Salary360.Application.Investments.Queries;

public sealed class ListInvestmentMovementsQueryHandler(
    IInvestmentRepository investmentRepository,
    ICurrentUser currentUser) : IQueryHandler<ListInvestmentMovementsQuery, PagedInvestmentMovementsDto>
{
    public async Task<PagedInvestmentMovementsDto> HandleAsync(
        ListInvestmentMovementsQuery request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var investment = await investmentRepository.GetByIdForUserAsync(request.InvestmentId, userId, cancellationToken)
            ?? throw new NotFoundException("Investment", request.InvestmentId, "investment_not_found");

        var query = investment.Movements.AsEnumerable();
        if (request.Kind.HasValue)
            query = query.Where(movement => movement.Kind == request.Kind.Value);

        var ordered = query
            .OrderByDescending(movement => movement.Year)
            .ThenByDescending(movement => movement.Month)
            .ThenByDescending(movement => movement.CreatedAtUtc)
            .ToList();

        var total = ordered.Count;
        var items = ordered
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(InvestmentMetricsBuilder.ToMovementDto)
            .ToList();

        return new PagedInvestmentMovementsDto(items, request.Page, request.PageSize, total);
    }
}
