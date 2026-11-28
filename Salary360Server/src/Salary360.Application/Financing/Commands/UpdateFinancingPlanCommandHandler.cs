using Salary360.Application.Common.Exceptions;
using Salary360.Application.Financing.Dtos;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Enums;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Financing.Commands;

public sealed class UpdateFinancingPlanCommandHandler(
    IFinancingPlanRepository planRepository,
    IGoalRepository goalRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time) : ICommandHandler<UpdateFinancingPlanCommand, FinancingPlanListItemDto>
{
    public async Task<FinancingPlanListItemDto> HandleAsync(
        UpdateFinancingPlanCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var plan = await planRepository.GetByIdForUserAsync(request.Id, userId, cancellationToken)
            ?? throw new NotFoundException("FinancingPlan", request.Id, "plan_not_found");

        if (plan.Status == FinancingPlanStatus.Planning && request.DownPaymentGoalId is Guid goalId)
        {
            var goal = await goalRepository.GetByIdForUserAsync(goalId, userId, cancellationToken)
                ?? throw new NotFoundException("Goal", goalId, "goal_not_found");
            if (goal.IsArchived)
                throw new ConflictException("Goal is archived.", "goal_archived");
        }

        var now = time.GetUtcNow().UtcDateTime;
        plan.Update(
            request.Name,
            request.AssetType,
            request.AssetValue,
            request.DownPayment,
            request.TermMonths,
            request.DownPaymentGoalId,
            request.Notes,
            now);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return FinancingPlanMapper.ToListItem(plan);
    }
}
