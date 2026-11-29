using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Investments.Dtos;

namespace Salary360.Application.Investments.Queries;

public sealed record GetInvestmentProjectionQuery(
    Guid? InvestmentId,
    decimal? MonthlyContribution,
    decimal AnnualRatePercent,
    int HorizonMonths) : IQuery<InvestmentProjectionDto>;
