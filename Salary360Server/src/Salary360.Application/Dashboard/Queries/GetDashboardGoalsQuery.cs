using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Dashboard.Queries;

public sealed record GetDashboardGoalsQuery(int Limit = 3) : IQuery<DashboardGoalsDto>;