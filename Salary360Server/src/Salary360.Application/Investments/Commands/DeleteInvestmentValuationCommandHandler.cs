using Salary360.Application.Common.Exceptions;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Investments.Commands;

public sealed class DeleteInvestmentValuationCommandHandler(
    IInvestmentRepository investmentRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time) : ICommandHandler<DeleteInvestmentValuationCommand, bool>
{
    public async Task<bool> HandleAsync(
        DeleteInvestmentValuationCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var investment = await investmentRepository.GetByIdForUserAsync(request.InvestmentId, userId, cancellationToken)
            ?? throw new NotFoundException("Investment", request.InvestmentId, "investment_not_found");

        var valuation = investment.Valuations.FirstOrDefault(item => item.Id == request.ValuationId);
        investment.RemoveValuation(request.ValuationId, time.GetUtcNow().UtcDateTime);
        if (valuation is not null)
            investmentRepository.RemoveValuation(valuation);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
