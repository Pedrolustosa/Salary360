using Salary360.Domain.Enums;

namespace Salary360.Application.Allocations.Dtos;

public sealed record AllocationLineDto(
    Guid Id,
    string Name,
    AllocationLineType Type,
    decimal Amount,
    int Order,
    Guid? GoalId,
    string? GoalName,
    Guid? InvestmentId,
    string? InvestmentName);
