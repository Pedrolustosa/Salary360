using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Dashboard.Queries;

public sealed record GetDashboardCashFlowQuery(int EndYear, int EndMonth, int Months = 12) : IQuery<DashboardCashFlowDto>;