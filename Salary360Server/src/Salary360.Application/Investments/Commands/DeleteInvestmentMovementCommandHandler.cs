using Salary360.Application.Common.Exceptions;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Investments.Commands;

public sealed class DeleteInvestmentMovementCommandHandler(
    IInvestmentRepository investmentRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time) : ICommandHandler<DeleteInvestmentMovementCommand, bool>
{
    public async Task<bool> HandleAsync(
        DeleteInvestmentMovementCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var investment = await investmentRepository.GetByIdForUserAsync(request.InvestmentId, userId, cancellationToken)
            ?? throw new NotFoundException("Investment", request.InvestmentId, "investment_not_found");

        investment.RemoveMovement(request.MovementId, time.GetUtcNow().UtcDateTime);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
