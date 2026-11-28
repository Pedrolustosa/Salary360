using Salary360.Application.Financing.Dtos;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Financing.Queries;

public sealed record GetFinancingComparisonQuery(
    Guid PlanId,
    decimal MinPercent = 0m,
    decimal MaxPercent = 40m,
    decimal StepPercent = 5m) : IQuery<FinancingPlanComparisonDto>;
