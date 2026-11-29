using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Requests.Investments;

public sealed record UpdateInvestmentMovementRequest(
    MovementKind Kind,
    decimal Amount,
    int Year,
    int Month,
    string? Note);
