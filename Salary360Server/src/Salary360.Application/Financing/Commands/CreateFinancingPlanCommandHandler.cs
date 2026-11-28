using Salary360.Application.Common.Exceptions;
using Salary360.Application.Financing.Dtos;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Entities;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Financing.Commands;

public sealed class CreateFinancingPlanCommandHandler(
    IFinancingPlanRepository planRepository,
    IGoalRepository goalRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time) : ICommandHandler<CreateFinancingPlanCommand, FinancingPlanListItemDto>
{
    public async Task<FinancingPlanListItemDto> HandleAsync(
        CreateFinancingPlanCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        if (await planRepository.CountForUserAsync(userId, cancellationToken) >= FinancingPlan.MaxPerUser)
            throw new ConflictException("Too many financing plans for this user.", "too_many_plans");

        if (request.DownPaymentGoalId is Guid goalId)
        {
            var goal = await goalRepository.GetByIdForUserAsync(goalId, userId, cancellationToken)
                ?? throw new NotFoundException("Goal", goalId, "goal_not_found");
            if (goal.IsArchived)
                throw new ConflictException("Goal is archived.", "goal_archived");
        }

        var now = time.GetUtcNow().UtcDateTime;
        var plan = new FinancingPlan(
            userId,
            request.Name,
            request.AssetType,
            request.AssetValue,
            request.DownPayment,
            request.TermMonths,
            request.DownPaymentGoalId,
            request.Notes,
            now);

        planRepository.Add(plan);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return FinancingPlanMapper.ToListItem(plan);
    }
}
