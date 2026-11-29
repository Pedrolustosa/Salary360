using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Investments.Dtos;
using Salary360.Domain.Enums;

namespace Salary360.Application.Investments.Commands;

public sealed record UpdateInvestmentMovementCommand(
    Guid InvestmentId,
    Guid MovementId,
    MovementKind Kind,
    decimal Amount,
    int Year,
    int Month,
    string? Note) : ICommand<InvestmentMovementDto>;
