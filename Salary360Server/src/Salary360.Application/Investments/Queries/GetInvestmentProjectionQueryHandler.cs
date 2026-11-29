using Salary360.Application.Common;
using Salary360.Application.Common.Exceptions;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Application.Investments.Dtos;
using Salary360.Application.Investments.Interfaces;
using Salary360.Domain.Common;
using Salary360.Domain.Entities;

namespace Salary360.Application.Investments.Queries;

public sealed class GetInvestmentProjectionQueryHandler(
    IInvestmentRepository investmentRepository,
    IInvestmentProjectionCalculator projectionCalculator,
    ICurrentUser currentUser,
    TimeProvider time) : IQueryHandler<GetInvestmentProjectionQuery, InvestmentProjectionDto>
{
    public async Task<InvestmentProjectionDto> HandleAsync(
        GetInvestmentProjectionQuery request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        IReadOnlyList<Investment> investments;
        if (request.InvestmentId.HasValue)
        {
            var investment = await investmentRepository.GetByIdForUserAsync(
                    request.InvestmentId.Value, userId, cancellationToken)
                ?? throw new NotFoundException("Investment", request.InvestmentId.Value, "investment_not_found");
            investments = [investment];
        }
        else
        {
            investments = await investmentRepository.ListForPortfolioAsync(userId, false, cancellationToken);
        }

        var (year, month) = Competence.Current(time);
        var startValue = Money.Round(investments.Sum(investment => investment.CurrentValue));
        var monthlyContribution = request.MonthlyContribution
            ?? projectionCalculator.AverageNetContribution(
                investments, year, month, InvestmentLimits.AverageContributionMonths);

        return projectionCalculator.Calculate(
            startValue,
            monthlyContribution,
            request.AnnualRatePercent,
            request.HorizonMonths,
            year,
            month);
    }
}
