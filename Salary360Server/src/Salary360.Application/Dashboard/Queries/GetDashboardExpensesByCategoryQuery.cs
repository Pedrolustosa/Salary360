using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Dashboard.Queries;

public sealed record GetDashboardExpensesByCategoryQuery(int Year, int Month, int Top = 5)
    : IQuery<DashboardExpensesByCategoryDto>;