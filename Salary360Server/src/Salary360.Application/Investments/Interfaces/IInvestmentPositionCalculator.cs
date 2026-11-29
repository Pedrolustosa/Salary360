using Salary360.Application.Investments.Models;
using Salary360.Domain.Entities;

namespace Salary360.Application.Investments.Interfaces;

public interface IInvestmentPositionCalculator
{
    decimal NetInvested(Investment investment);

    InvestmentCurrentValue CurrentValue(Investment investment);

    decimal Result(decimal currentValue, decimal netInvested);

    decimal? AccumulatedReturnPercent(decimal currentValue, decimal netInvested);
}
