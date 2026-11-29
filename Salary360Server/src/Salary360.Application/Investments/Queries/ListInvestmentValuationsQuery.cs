using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Investments.Dtos;

namespace Salary360.Application.Investments.Queries;

public sealed record ListInvestmentValuationsQuery(
    Guid InvestmentId,
    int Page,
    int PageSize) : IQuery<PagedInvestmentValuationsDto>;
