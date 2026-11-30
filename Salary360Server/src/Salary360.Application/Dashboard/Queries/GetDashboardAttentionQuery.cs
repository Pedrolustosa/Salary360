using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Dashboard.Queries;

public sealed record GetDashboardAttentionQuery(int Year, int Month) : IQuery<DashboardAttentionDto>;