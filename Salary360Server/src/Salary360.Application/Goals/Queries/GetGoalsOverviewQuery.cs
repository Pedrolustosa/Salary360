using Salary360.Application.Goals.Dtos;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Goals.Queries;

public sealed record GetGoalsOverviewQuery : IQuery<GoalsOverviewDto>;
