using Salary360.Application.Common.Exceptions;
using Salary360.Application.Goals.Dtos;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Goals.Commands;

public sealed class UpdateGoalCommandHandler(
    IGoalRepository goalRepository,
    ISalaryAllocationRepository allocationRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time,
    GoalMetricsBuilder metricsBuilder) : ICommandHandler<UpdateGoalCommand, GoalListItemDto>
{
    public async Task<GoalListItemDto> HandleAsync(
        UpdateGoalCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var goal = await goalRepository.GetByIdForUserAsync(request.Id, userId, cancellationToken)
            ?? throw new NotFoundException("Goal", request.Id, "goal_not_found");

        var (currentYear, currentMonth) = GoalCompetence.Current(time);
        if (!goal.IsCompleted
            && GoalCompetence.IsBefore(request.DeadlineYear, request.DeadlineMonth, currentYear, currentMonth))
            throw new Domain.Common.DomainException("Deadline is in the past.", "deadline_in_past");

        goal.Update(
            request.Name,
            request.Type,
            request.TargetAmount,
            request.InitialAmount,
            request.DeadlineYear,
            request.DeadlineMonth,
            request.ColorKey,
            request.IconKey,
            request.Notes,
            time.GetUtcNow().UtcDateTime);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var planned = await allocationRepository.SumPlannedForGoalInMonthAsync(
            userId, goal.Id, currentYear, currentMonth, cancellationToken);
        return metricsBuilder.ToListItem(goal, currentYear, currentMonth, planned);
    }
}
