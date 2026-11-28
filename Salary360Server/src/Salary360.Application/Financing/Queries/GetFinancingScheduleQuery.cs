using Salary360.Application.Financing.Dtos;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Financing.Queries;

public sealed record GetFinancingScheduleQuery(
    Guid PlanId,
    Guid? ProposalId = null,
    int Page = 1,
    int PageSize = 120) : IQuery<PagedFinancingScheduleDto>;
