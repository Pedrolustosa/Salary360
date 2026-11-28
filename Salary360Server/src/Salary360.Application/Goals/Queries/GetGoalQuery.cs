using Salary360.Application.Goals.Dtos;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Goals.Queries;

public sealed record GetGoalQuery(Guid Id) : IQuery<GoalDetailDto>;
