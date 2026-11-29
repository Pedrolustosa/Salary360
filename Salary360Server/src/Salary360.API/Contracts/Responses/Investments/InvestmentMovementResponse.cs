using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Responses.Investments;

public sealed record InvestmentMovementResponse(
    Guid Id,
    MovementKind Kind,
    decimal Amount,
    int Year,
    int Month,
    string? Note,
    DateTime CreatedAtUtc);
