using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Investments.Dtos;
using Salary360.Domain.Enums;

namespace Salary360.Application.Investments.Queries;

public sealed record ListInvestmentMovementsQuery(
    Guid InvestmentId,
    MovementKind? Kind,
    int Page,
    int PageSize) : IQuery<PagedInvestmentMovementsDto>;
