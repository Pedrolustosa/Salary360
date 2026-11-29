using Salary360.Domain.Enums;

namespace Salary360.Application.Investments.Dtos;

public sealed record InvestmentMovementDto(
    Guid Id,
    MovementKind Kind,
    decimal Amount,
    int Year,
    int Month,
    string? Note,
    DateTime CreatedAtUtc);
