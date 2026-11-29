using Salary360.Application.Common;
using Salary360.Application.Common.Exceptions;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Application.Investments.Dtos;

namespace Salary360.Application.Investments.Queries;

public sealed class GetInvestmentQueryHandler(
    IInvestmentRepository investmentRepository,
    ISalaryAllocationRepository allocationRepository,
    ICurrentUser currentUser,
    TimeProvider time,
    InvestmentMetricsBuilder metricsBuilder) : IQueryHandler<GetInvestmentQuery, InvestmentDetailDto>
{
    public async Task<InvestmentDetailDto> HandleAsync(
        GetInvestmentQuery request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var investment = await investmentRepository.GetByIdForUserAsync(request.Id, userId, cancellationToken)
            ?? throw new NotFoundException("Investment", request.Id, "investment_not_found");

        var (year, month) = Competence.Current(time);
        var planned = await allocationRepository.GetPlannedAmountsByInvestmentAsync(
            userId, year, month, cancellationToken);
        var portfolio = await investmentRepository.ListForPortfolioAsync(userId, false, cancellationToken);
        return metricsBuilder.ToDetail(
            investment,
            year,
            month,
            planned.GetValueOrDefault(investment.Id),
            InvestmentMetricsBuilder.ShareOfPortfolio(investment, portfolio));
    }
}
