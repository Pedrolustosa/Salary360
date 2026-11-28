using Salary360.Application.Goals.Dtos;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Domain.Enums;

namespace Salary360.Application.Goals.Queries;

public sealed record ListGoalContributionsQuery(
    Guid GoalId,
    ContributionKind? Kind,
    int Page,
    int PageSize) : IQuery<PagedGoalContributionsDto>;
