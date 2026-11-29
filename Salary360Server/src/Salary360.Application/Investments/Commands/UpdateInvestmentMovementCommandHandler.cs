using Salary360.Application.Common.Exceptions;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Application.Investments.Dtos;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Investments.Commands;

public sealed class UpdateInvestmentMovementCommandHandler(
    IInvestmentRepository investmentRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time) : ICommandHandler<UpdateInvestmentMovementCommand, InvestmentMovementDto>
{
    public async Task<InvestmentMovementDto> HandleAsync(
        UpdateInvestmentMovementCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var investment = await investmentRepository.GetByIdForUserAsync(request.InvestmentId, userId, cancellationToken)
            ?? throw new NotFoundException("Investment", request.InvestmentId, "investment_not_found");

        investment.UpdateMovement(
            request.MovementId,
            request.Kind,
            request.Amount,
            request.Year,
            request.Month,
            request.Note,
            time.GetUtcNow().UtcDateTime);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var movement = investment.Movements.First(item => item.Id == request.MovementId);
        return InvestmentMetricsBuilder.ToMovementDto(movement);
    }
}
