using Salary360.Application.Common.Exceptions;
using Salary360.Application.Goals.Dtos;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Entities;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Goals.Commands;

public sealed class CreateGoalCommandHandler(
    IGoalRepository goalRepository,
    ISalaryAllocationRepository allocationRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time,
    GoalMetricsBuilder metricsBuilder) : ICommandHandler<CreateGoalCommand, GoalListItemDto>
{
    public async Task<GoalListItemDto> HandleAsync(
        CreateGoalCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        if (await goalRepository.CountForUserAsync(userId, cancellationToken) >= Goal.MaxPerUser)
            throw new ConflictException("Too many goals for this user.", "too_many_goals");

        var (year, month) = GoalCompetence.Current(time);
        var now = time.GetUtcNow().UtcDateTime;
        var goal = new Goal(
            userId,
            request.Name,
            request.Type,
            request.TargetAmount,
            request.InitialAmount,
            year,
            month,
            request.DeadlineYear,
            request.DeadlineMonth,
            request.ColorKey,
            request.IconKey,
            request.Notes,
            now);

        goalRepository.Add(goal);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var planned = await allocationRepository.SumPlannedForGoalInMonthAsync(
            userId, goal.Id, year, month, cancellationToken);
        return metricsBuilder.ToListItem(goal, year, month, planned);
    }
}
