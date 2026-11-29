using Salary360.Application.Investments.Dtos;
using Salary360.Application.Investments.Interfaces;
using Salary360.Domain.Common;
using Salary360.Domain.Entities;

namespace Salary360.Application.Investments.Services;

public sealed class PortfolioSeriesBuilder : IPortfolioSeriesBuilder
{
    public IReadOnlyList<PortfolioSeriesPointDto> Build(
        IReadOnlyList<Investment> investments, int fromYear, int fromMonth, int toYear, int toMonth)
    {
        var points = new List<PortfolioSeriesPointDto>();
        var cursor = new DateOnly(fromYear, fromMonth, 1);
        var end = new DateOnly(toYear, toMonth, 1);

        while (cursor <= end)
        {
            var year = cursor.Year;
            var month = cursor.Month;
            var value = Money.Round(investments.Sum(investment => investment.KnownValueAt(year, month)));
            var netInvested = Money.Round(investments.Sum(investment => investment.NetInvestedUntil(year, month)));
            var estimated = investments.Any(investment => IsEstimatedAt(investment, year, month));

            points.Add(new PortfolioSeriesPointDto(year, month, value, netInvested, estimated));
            cursor = cursor.AddMonths(1);
        }

        return points;
    }

    public IReadOnlyList<InvestmentSeriesPointDto> BuildForInvestment(Investment investment, int toYear, int toMonth)
    {
        var first = InvestmentMovementMath.FirstActivity([investment]);
        if (first is null)
            return [];

        var start = new DateOnly(first.Value.Year, first.Value.Month, 1);
        var end = new DateOnly(toYear, toMonth, 1);
        if (start > end)
            return [];

        var earliest = end.AddMonths(-(InvestmentLimits.MaxSeriesMonths - 1));
        if (start < earliest)
            start = earliest;

        return Build([investment], start.Year, start.Month, end.Year, end.Month)
            .Select(point => new InvestmentSeriesPointDto(
                point.Year, point.Month, point.CurrentValue, point.NetInvested, point.IsEstimatedFromCost))
            .ToList();
    }

    public int ContributionStreak(IReadOnlyList<Investment> investments, int year, int month)
    {
        var cursor = new DateOnly(year, month, 1);
        if (ContributedIn(investments, cursor) <= 0m)
            cursor = cursor.AddMonths(-1);

        var streak = 0;
        for (var index = 0; index < InvestmentLimits.ContributionStreakLookbackMonths; index++)
        {
            if (ContributedIn(investments, cursor) <= 0m)
                break;

            streak++;
            cursor = cursor.AddMonths(-1);
        }

        return streak;
    }

    private static decimal ContributedIn(IReadOnlyList<Investment> investments, DateOnly month)
        => investments.Sum(investment => InvestmentMovementMath.ContributionsInMonth(investment, month.Year, month.Month));

    private static bool IsEstimatedAt(Investment investment, int year, int month)
        => investment.Movements.Any(movement => InvestmentMovementMath.IsOnOrBefore(movement.Year, movement.Month, year, month))
            && !investment.Valuations.Any(valuation => InvestmentMovementMath.IsOnOrBefore(valuation.Year, valuation.Month, year, month));
}
