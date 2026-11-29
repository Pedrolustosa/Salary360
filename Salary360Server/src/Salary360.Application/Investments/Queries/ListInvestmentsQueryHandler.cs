using Salary360.Application.Common;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Application.Investments.Dtos;
using Salary360.Application.Investments.Enums;

namespace Salary360.Application.Investments.Queries;

public sealed class ListInvestmentsQueryHandler(
    IInvestmentRepository investmentRepository,
    ISalaryAllocationRepository allocationRepository,
    ICurrentUser currentUser,
    TimeProvider time,
    InvestmentMetricsBuilder metricsBuilder) : IQueryHandler<ListInvestmentsQuery, PagedInvestmentsDto>
{
    public async Task<PagedInvestmentsDto> HandleAsync(
        ListInvestmentsQuery request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var archived = request.Status == InvestmentListStatus.Archived;
        var typesInClass = request.Class.HasValue
            ? InvestmentClassMap.TypesForClass(request.Class.Value)
            : null;

        var (items, total) = await investmentRepository.ListAsync(
            userId,
            archived,
            request.Type,
            typesInClass,
            request.Page,
            request.PageSize,
            cancellationToken);

        var (year, month) = Competence.Current(time);
        var planned = await allocationRepository.GetPlannedAmountsByInvestmentAsync(
            userId, year, month, cancellationToken);
        var portfolio = await investmentRepository.ListForPortfolioAsync(userId, false, cancellationToken);

        var dtos = items
            .Select(investment => metricsBuilder.ToListItem(
                investment,
                year,
                month,
                planned.GetValueOrDefault(investment.Id),
                InvestmentMetricsBuilder.ShareOfPortfolio(investment, portfolio)))
            .ToList();

        return new PagedInvestmentsDto(dtos, request.Page, request.PageSize, total);
    }
}
