using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Investments.Dtos;
using Salary360.Application.Investments.Enums;
using Salary360.Domain.Enums;

namespace Salary360.Application.Investments.Queries;

public sealed record ListInvestmentsQuery(
    InvestmentListStatus Status,
    InvestmentType? Type,
    InvestmentClass? Class,
    int Page,
    int PageSize) : IQuery<PagedInvestmentsDto>;
