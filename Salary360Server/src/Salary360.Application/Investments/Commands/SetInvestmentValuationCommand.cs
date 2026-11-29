using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Investments.Dtos;

namespace Salary360.Application.Investments.Commands;

public sealed record SetInvestmentValuationCommand(
    Guid InvestmentId,
    int Year,
    int Month,
    decimal MarketValue) : ICommand<InvestmentValuationDto>;
