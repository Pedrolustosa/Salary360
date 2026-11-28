using Salary360.Application.Common.Exceptions;
using Salary360.Application.Goals.Dtos;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;

namespace Salary360.Application.Goals.Queries;

public sealed class ListGoalContributionsQueryHandler(
    IGoalRepository goalRepository,
    ICurrentUser currentUser) : IQueryHandler<ListGoalContributionsQuery, PagedGoalContributionsDto>
{
    public async Task<PagedGoalContributionsDto> HandleAsync(
        ListGoalContributionsQuery request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var goal = await goalRepository.GetByIdForUserAsync(request.GoalId, userId, cancellationToken)
            ?? throw new NotFoundException("Goal", request.GoalId, "goal_not_found");

        var query = goal.Contributions.AsEnumerable();
        if (request.Kind.HasValue)
            query = query.Where(contribution => contribution.Kind == request.Kind.Value);

        var ordered = query
            .OrderByDescending(contribution => contribution.Year)
            .ThenByDescending(contribution => contribution.Month)
            .ThenByDescending(contribution => contribution.CreatedAtUtc)
            .ToList();

        var total = ordered.Count;
        var items = ordered
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(contribution => new GoalContributionDto(
                contribution.Id,
                contribution.Kind,
                contribution.Amount,
                contribution.Year,
                contribution.Month,
                contribution.Note,
                contribution.CreatedAtUtc))
            .ToList();

        return new PagedGoalContributionsDto(items, request.Page, request.PageSize, total);
    }
}
