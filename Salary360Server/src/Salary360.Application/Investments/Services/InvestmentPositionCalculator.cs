using Salary360.Application.Investments.Interfaces;
using Salary360.Application.Investments.Models;
using Salary360.Domain.Common;
using Salary360.Domain.Entities;

namespace Salary360.Application.Investments.Services;

public sealed class InvestmentPositionCalculator : IInvestmentPositionCalculator
{
    public decimal NetInvested(Investment investment) => investment.NetInvested;

    public InvestmentCurrentValue CurrentValue(Investment investment)
    {
        var latest = investment.LatestValuation();
        return latest is null
            ? new InvestmentCurrentValue(investment.NetInvested, true, null, null)
            : new InvestmentCurrentValue(latest.MarketValue, false, latest.Year, latest.Month);
    }

    public decimal Result(decimal currentValue, decimal netInvested)
        => Money.Round(currentValue - netInvested);

    public decimal? AccumulatedReturnPercent(decimal currentValue, decimal netInvested)
    {
        if (netInvested <= 0m)
            return null;

        return Money.Round((currentValue - netInvested) / netInvested * 100m);
    }
}
