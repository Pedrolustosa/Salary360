using Salary360.Application.Common;
using Salary360.Application.Common.Exceptions;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Application.Investments.Dtos;
using Salary360.Domain.Entities;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Investments.Commands;

public sealed class CreateInvestmentCommandHandler(
    IInvestmentRepository investmentRepository,
    ISalaryAllocationRepository allocationRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time,
    InvestmentMetricsBuilder metricsBuilder) : ICommandHandler<CreateInvestmentCommand, InvestmentListItemDto>
{
    public async Task<InvestmentListItemDto> HandleAsync(
        CreateInvestmentCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        if (await investmentRepository.CountForUserAsync(userId, cancellationToken) >= Investment.MaxPerUser)
            throw new ConflictException("Too many investments for this user.", "too_many_investments");

        if (await investmentRepository.ExistsWithNameAsync(userId, request.Name, null, cancellationToken))
            throw new ConflictException("An investment with this name already exists.", "duplicate_investment_name");

        var investment = new Investment(
            userId,
            request.Name,
            request.Type,
            request.Institution,
            request.ColorKey,
            request.IconKey,
            request.Notes,
            time.GetUtcNow().UtcDateTime);

        investmentRepository.Add(investment);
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
