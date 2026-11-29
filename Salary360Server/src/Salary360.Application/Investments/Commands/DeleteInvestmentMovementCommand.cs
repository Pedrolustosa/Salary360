using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Investments.Commands;

public sealed record DeleteInvestmentMovementCommand(Guid InvestmentId, Guid MovementId) : ICommand<bool>;
