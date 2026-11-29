using Salary360.Application.Common.Exceptions;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Application.Investments.Dtos;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Investments.Commands;

public sealed class SetInvestmentValuationCommandHandler(
    IInvestmentRepository investmentRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time) : ICommandHandler<SetInvestmentValuationCommand, InvestmentValuationDto>
{
    public async Task<InvestmentValuationDto> HandleAsync(
        SetInvestmentValuationCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var investment = await investmentRepository.GetByIdForUserAsync(request.InvestmentId, userId, cancellationToken)
            ?? throw new NotFoundException("Investment", request.InvestmentId, "investment_not_found");

        var existed = investment.Valuations.Any(item => item.Year == request.Year && item.Month == request.Month);
        var valuation = investment.SetValuation(
            request.Year,
            request.Month,
            request.MarketValue,
            time.GetUtcNow().UtcDateTime);
        if (!existed)
            investmentRepository.AddValuation(valuation);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return InvestmentMetricsBuilder.ToValuationDto(valuation);
    }
}
