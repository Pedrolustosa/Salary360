using Salary360.Application.Common.Exceptions;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Application.Investments.Dtos;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Investments.Commands;

public sealed class DeleteInvestmentCommandHandler(
    IInvestmentRepository investmentRepository,
    ISalaryAllocationRepository allocationRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : ICommandHandler<DeleteInvestmentCommand, DeleteInvestmentResultDto>
{
    public async Task<DeleteInvestmentResultDto> HandleAsync(
        DeleteInvestmentCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var investment = await investmentRepository.GetByIdForUserAsync(request.Id, userId, cancellationToken)
            ?? throw new NotFoundException("Investment", request.Id, "investment_not_found");

        var unlinked = await allocationRepository.UnlinkInvestmentAsync(investment.Id, cancellationToken);
        investmentRepository.Remove(investment);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new DeleteInvestmentResultDto(request.Id, unlinked);
    }
}
