using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Investments.Dtos;

namespace Salary360.Application.Investments.Commands;

public sealed record SetInvestmentArchivedCommand(Guid Id, bool IsArchived) : ICommand<InvestmentListItemDto>;
