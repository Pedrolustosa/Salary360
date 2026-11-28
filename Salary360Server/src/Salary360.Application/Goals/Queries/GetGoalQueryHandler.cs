using Salary360.Application.Common.Exceptions;
using Salary360.Application.Goals.Dtos;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;

namespace Salary360.Application.Goals.Queries;

public sealed class GetGoalQueryHandler(
    IGoalRepository goalRepository,
    ISalaryAllocationRepository allocationRepository,
    ICurrentUser currentUser,
    TimeProvider time,
    GoalMetricsBuilder metricsBuilder) : IQueryHandler<GetGoalQuery, GoalDetailDto>
{
    public async Task<GoalDetailDto> HandleAsync(
        GetGoalQuery request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var goal = await goalRepository.GetByIdForUserAsync(request.Id, userId, cancellationToken)
            ?? throw new NotFoundException("Goal", request.Id, "goal_not_found");

        var (year, month) = GoalCompetence.Current(time);
        var planned = await allocationRepository.SumPlannedForGoalInMonthAsync(
            userId, goal.Id, year, month, cancellationToken);
        return metricsBuilder.ToDetail(goal, year, month, planned);
    }
}
