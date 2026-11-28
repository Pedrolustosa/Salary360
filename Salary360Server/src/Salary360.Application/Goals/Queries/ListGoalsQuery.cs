using Salary360.Application.Goals.Dtos;
using Salary360.Application.Goals.Enums;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Domain.Enums;

namespace Salary360.Application.Goals.Queries;

public sealed record ListGoalsQuery(
    GoalListStatus Status,
    GoalType? Type,
    int Page,
    int PageSize) : IQuery<PagedGoalsDto>;
