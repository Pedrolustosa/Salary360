using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Investments.Dtos;

namespace Salary360.Application.Investments.Queries;

public sealed record GetPortfolioSeriesQuery(
    int FromYear,
    int FromMonth,
    int ToYear,
    int ToMonth) : IQuery<IReadOnlyList<PortfolioSeriesPointDto>>;
