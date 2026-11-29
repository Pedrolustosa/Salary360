using Salary360.Application.Common;
using Salary360.Application.Common.Exceptions;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Application.Investments.Dtos;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Investments.Commands;

public sealed class UpdateInvestmentCommandHandler(
    IInvestmentRepository investmentRepository,
    ISalaryAllocationRepository allocationRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time,
    InvestmentMetricsBuilder metricsBuilder) : ICommandHandler<UpdateInvestmentCommand, InvestmentListItemDto>
{
    public async Task<InvestmentListItemDto> HandleAsync(
        UpdateInvestmentCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var investment = await investmentRepository.GetByIdForUserAsync(request.Id, userId, cancellationToken)
            ?? throw new NotFoundException("Investment", request.Id, "investment_not_found");

        if (await investmentRepository.ExistsWithNameAsync(userId, request.Name, investment.Id, cancellationToken))
            throw new ConflictException("An investment with this name already exists.", "duplicate_investment_name");

        investment.Update(
            request.Name,
            request.Type,
            request.Institution,
            request.ColorKey,
            request.IconKey,
            request.Notes,
            time.GetUtcNow().UtcDateTime);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var (year, month) = Competence.Current(time);
        var planned = await allocationRepository.GetPlannedAmountsByInvestmentAsync(
            userId, year, month, cancellationToken);
        var portfolio = await investmentRepository.ListForPortfolioAsync(userId, false, cancellationToken);
        return metricsBuilder.ToListItem(
            investment,
            year,
            month,
            planned.GetValueOrDefault(investment.Id),
            InvestmentMetricsBuilder.ShareOfPortfolio(investment, portfolio));
    }
}
