using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Investments.Dtos;
using Salary360.Domain.Enums;

namespace Salary360.Application.Investments.Commands;

public sealed record AddInvestmentMovementCommand(
    Guid InvestmentId,
    MovementKind Kind,
    decimal Amount,
    int Year,
    int Month,
    string? Note) : ICommand<InvestmentMovementDto>;
