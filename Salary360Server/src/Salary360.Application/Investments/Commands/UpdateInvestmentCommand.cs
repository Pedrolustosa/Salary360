using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Investments.Dtos;
using Salary360.Domain.Enums;

namespace Salary360.Application.Investments.Commands;

public sealed record UpdateInvestmentCommand(
    Guid Id,
    string Name,
    InvestmentType Type,
    string? Institution,
    CategoryColor ColorKey,
    CategoryIcon IconKey,
    string? Notes) : ICommand<InvestmentListItemDto>;
