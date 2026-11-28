using Salary360.Application.Common.Exceptions;
using Salary360.Application.Goals.Dtos;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Goals.Commands;

public sealed class SetGoalArchivedCommandHandler(
    IGoalRepository goalRepository,
    ISalaryAllocationRepository allocationRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time,
    GoalMetricsBuilder metricsBuilder) : ICommandHandler<SetGoalArchivedCommand, GoalListItemDto>
{
    public async Task<GoalListItemDto> HandleAsync(
        SetGoalArchivedCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var goal = await goalRepository.GetByIdForUserAsync(request.Id, userId, cancellationToken)
            ?? throw new NotFoundException("Goal", request.Id, "goal_not_found");

        goal.SetArchived(request.IsArchived, time.GetUtcNow().UtcDateTime);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var (year, month) = GoalCompetence.Current(time);
        var planned = await allocationRepository.SumPlannedForGoalInMonthAsync(
            userId, goal.Id, year, month, cancellationToken);
        return metricsBuilder.ToListItem(goal, year, month, planned);
    }
}
