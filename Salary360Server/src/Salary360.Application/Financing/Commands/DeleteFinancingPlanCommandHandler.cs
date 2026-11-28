using Salary360.Application.Common.Exceptions;
using Salary360.Application.Financing.Dtos;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Financing.Commands;

public sealed class DeleteFinancingPlanCommandHandler(
    IFinancingPlanRepository planRepository,
    IExpenseRepository expenseRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : ICommandHandler<DeleteFinancingPlanCommand, DeleteFinancingPlanResultDto>
{
    public async Task<DeleteFinancingPlanResultDto> HandleAsync(
        DeleteFinancingPlanCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var plan = await planRepository.GetByIdForUserAsync(request.Id, userId, cancellationToken)
            ?? throw new NotFoundException("FinancingPlan", request.Id, "plan_not_found");

        var linked = await expenseRepository.ListByFinancingPlanAsync(userId, plan.Id, cancellationToken);
        var unlinked = linked.Count;

        planRepository.Remove(plan);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new DeleteFinancingPlanResultDto(request.Id, unlinked);
    }
}
