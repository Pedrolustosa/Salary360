using Salary360.Domain.Enums;

namespace Salary360.Application.Allocations.Dtos;

public sealed record AllocationLineInputDto(
    string Name,
    AllocationLineType Type,
    decimal Amount,
    Guid? GoalId,
    Guid? InvestmentId);
