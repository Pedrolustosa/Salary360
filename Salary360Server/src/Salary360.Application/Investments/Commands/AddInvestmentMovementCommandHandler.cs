using Salary360.Application.Common.Exceptions;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Application.Investments.Dtos;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Investments.Commands;

public sealed class AddInvestmentMovementCommandHandler(
    IInvestmentRepository investmentRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time) : ICommandHandler<AddInvestmentMovementCommand, InvestmentMovementDto>
{
    public async Task<InvestmentMovementDto> HandleAsync(
        AddInvestmentMovementCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var investment = await investmentRepository.GetByIdForUserAsync(request.InvestmentId, userId, cancellationToken)
            ?? throw new NotFoundException("Investment", request.InvestmentId, "investment_not_found");

        var movement = investment.AddMovement(
            request.Kind,
            request.Amount,
            request.Year,
            request.Month,
            request.Note,
            time.GetUtcNow().UtcDateTime);
        investmentRepository.AddMovement(movement);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return InvestmentMetricsBuilder.ToMovementDto(movement);
    }
}
