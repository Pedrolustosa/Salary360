using Salary360.Application.Financing.Dtos;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Queries;

public sealed record ListFinancingPlansQuery(FinancingPlanStatus? Status = null)
    : IQuery<IReadOnlyList<FinancingPlanListItemDto>>;
