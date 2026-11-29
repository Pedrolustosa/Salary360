using Salary360.Application.Investments.Dtos;
using Salary360.Application.Investments.Interfaces;
using Salary360.Domain.Common;
using Salary360.Domain.Entities;

namespace Salary360.Application.Investments;

public sealed class InvestmentMetricsBuilder(
    IInvestmentPositionCalculator positionCalculator,
    IPortfolioSeriesBuilder seriesBuilder,
    IInvestmentReturnCalculator returnCalculator)
{
    public InvestmentListItemDto ToListItem(
        Investment investment,
        int currentYear,
        int currentMonth,
        decimal plannedThisMonth,
        decimal? shareOfPortfolioPercent)
    {
        var netInvested = positionCalculator.NetInvested(investment);
        var current = positionCalculator.CurrentValue(investment);
        var contributed = InvestmentMovementMath.ContributionsInMonth(investment, currentYear, currentMonth);
        var pending = plannedThisMonth - contributed;
        if (pending < 0)
            pending = 0m;

        return new InvestmentListItemDto(
            investment.Id,
            investment.Name,
            investment.Type,
            InvestmentClassMap.For(investment.Type),
            investment.Institution,
            investment.ColorKey,
            investment.IconKey,
            investment.IsArchived,
            netInvested,
            current.Value,
            current.AsOfYear,
            current.AsOfMonth,
            current.IsEstimatedFromCost,
            positionCalculator.Result(current.Value, netInvested),
            positionCalculator.AccumulatedReturnPercent(current.Value, netInvested),
            shareOfPortfolioPercent,
            Money.Round(plannedThisMonth),
            contributed,
            Money.Round(pending),
            investment.Notes,
            investment.CreatedAtUtc,
            investment.UpdatedAtUtc);
    }

    public InvestmentDetailDto ToDetail(
        Investment investment,
        int currentYear,
        int currentMonth,
        decimal plannedThisMonth,
        decimal? shareOfPortfolioPercent)
    {
        var item = ToListItem(investment, currentYear, currentMonth, plannedThisMonth, shareOfPortfolioPercent);
        var series = seriesBuilder.BuildForInvestment(investment, currentYear, currentMonth);
        var monthlyReturns = series.Count == 0
            ? []
            : returnCalculator.BuildMonthlyReturns(
                investment, series[0].Year, series[0].Month, currentYear, currentMonth);

        return new InvestmentDetailDto(
            item.Id,
            item.Name,
            item.Type,
            item.Class,
            item.Institution,
            item.ColorKey,
            item.IconKey,
            item.IsArchived,
            item.NetInvested,
            item.CurrentValue,
            item.ValueAsOfYear,
            item.ValueAsOfMonth,
            item.IsEstimatedFromCost,
            item.Result,
            item.ReturnPercent,
            item.ShareOfPortfolioPercent,
            item.PlannedThisMonth,
            item.ContributedThisMonth,
            item.PendingThisMonth,
            item.Notes,
            series,
            monthlyReturns,
            item.CreatedAtUtc,
            item.UpdatedAtUtc);
    }

    public static decimal? ShareOfPortfolio(Investment investment, IReadOnlyList<Investment> activePortfolio)
    {
        if (investment.IsArchived)
            return null;

        var total = activePortfolio.Where(item => item.CurrentValue > 0m).Sum(item => item.CurrentValue);
        if (total <= 0m)
            return null;

        return Money.Round(Math.Max(0m, investment.CurrentValue) / total * 100m);
    }

    public static InvestmentMovementDto ToMovementDto(InvestmentMovement movement)
        => new(
            movement.Id,
            movement.Kind,
            movement.Amount,
            movement.Year,
            movement.Month,
            movement.Note,
            movement.CreatedAtUtc);

    public static InvestmentValuationDto ToValuationDto(InvestmentValuation valuation)
        => new(
            valuation.Id,
            valuation.Year,
            valuation.Month,
            valuation.MarketValue,
            valuation.CreatedAtUtc,
            valuation.UpdatedAtUtc);
}
