using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Investments.Commands;

public sealed record DeleteInvestmentValuationCommand(Guid InvestmentId, Guid ValuationId) : ICommand<bool>;
