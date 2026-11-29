using Salary360.Application.Investments.Dtos;
using Salary360.Application.Investments.Interfaces;
using Salary360.Domain.Common;
using Salary360.Domain.Entities;

namespace Salary360.Application.Investments.Services;

public sealed class InvestmentReturnCalculator : IInvestmentReturnCalculator
{
    public decimal? ModifiedDietz(decimal startValue, decimal endValue, decimal netFlows)
    {
        var denominator = startValue + netFlows / 2m;
        if (denominator <= 0m)
            return null;

        return (endValue - startValue - netFlows) / denominator;
    }

    public IReadOnlyList<MonthlyReturnPointDto> BuildMonthlyReturns(
        Investment investment, int fromYear, int fromMonth, int toYear, int toMonth)
    {
        var firstValuation = investment.Valuations
            .OrderBy(valuation => valuation.Year)
            .ThenBy(valuation => valuation.Month)
            .FirstOrDefault();
        if (firstValuation is null)
            return [];

        var cursor = new DateOnly(fromYear, fromMonth, 1);
        var firstValuationMonth = new DateOnly(firstValuation.Year, firstValuation.Month, 1);
        if (cursor < firstValuationMonth)
            cursor = firstValuationMonth;

        var end = new DateOnly(toYear, toMonth, 1);
        var points = new List<MonthlyReturnPointDto>();
        while (cursor <= end)
        {
            var previous = cursor.AddMonths(-1);
            var ratio = ModifiedDietz(
                investment.KnownValueAt(previous.Year, previous.Month),
                investment.KnownValueAt(cursor.Year, cursor.Month),
                InvestmentMovementMath.NetFlowsInMonth(investment, cursor.Year, cursor.Month));

            if (ratio is not null)
                points.Add(new MonthlyReturnPointDto(cursor.Year, cursor.Month, ToPercent(ratio.Value)));

            cursor = cursor.AddMonths(1);
        }

        return points;
    }

    public decimal? PortfolioMonthReturnPercent(IReadOnlyList<Investment> investments, int year, int month)
    {
        var previous = new DateOnly(year, month, 1).AddMonths(-1);
        var startValue = investments.Sum(investment => investment.KnownValueAt(previous.Year, previous.Month));
        var endValue = investments.Sum(investment => investment.KnownValueAt(year, month));
        var flows = investments.Sum(investment => InvestmentMovementMath.NetFlowsInMonth(investment, year, month));

        var ratio = ModifiedDietz(startValue, endValue, flows);
        return ratio is null ? null : ToPercent(ratio.Value);
    }

    public decimal? RealReturnPercent(decimal nominalReturnPercent, decimal inflationPercent)
    {
        var inflationFactor = 1m + inflationPercent / 100m;
        if (inflationFactor <= 0m)
            return null;

        var real = (1m + nominalReturnPercent / 100m) / inflationFactor - 1m;
        return Money.Round(real * 100m);
    }

    private static decimal ToPercent(decimal ratio) => Money.Round(ratio * 100m);
}
