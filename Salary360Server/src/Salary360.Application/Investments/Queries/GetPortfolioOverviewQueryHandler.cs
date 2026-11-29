using Salary360.Application.Common;
using Salary360.Application.Common.Interfaces;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Application.Investments.Dtos;
using Salary360.Application.Investments.Interfaces;
using Salary360.Domain.Common;

namespace Salary360.Application.Investments.Queries;

public sealed class GetPortfolioOverviewQueryHandler(
    IInvestmentRepository investmentRepository,
    ISalaryAllocationRepository allocationRepository,
    IInvestmentPositionCalculator positionCalculator,
    IInvestmentReturnCalculator returnCalculator,
    IPortfolioSeriesBuilder seriesBuilder,
    IPortfolioCompositionCalculator compositionCalculator,
    IPortfolioInsightGenerator insightGenerator,
    IInflationProvider inflationProvider,
    ICurrentUser currentUser,
    TimeProvider time) : IQueryHandler<GetPortfolioOverviewQuery, PortfolioOverviewDto>
{
    public async Task<PortfolioOverviewDto> HandleAsync(
        GetPortfolioOverviewQuery request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var investments = await investmentRepository.ListForPortfolioAsync(userId, false, cancellationToken);
        var (year, month) = Competence.Current(time);

        var totalNetInvested = Money.Round(investments.Sum(positionCalculator.NetInvested));
        var totalCurrentValue = Money.Round(investments.Sum(investment => positionCalculator.CurrentValue(investment).Value));
        var totalResult = positionCalculator.Result(totalCurrentValue, totalNetInvested);
        var returnPercent = positionCalculator.AccumulatedReturnPercent(totalCurrentValue, totalNetInvested);
        var isEstimated = investments.Any(investment => investment.IsEstimatedFromCost && investment.Movements.Count > 0);

        var byClass = compositionCalculator.ByClass(investments);
        var byType = compositionCalculator.ByType(investments);
        var holdings = compositionCalculator.HoldingShares(investments);

        var planned = await allocationRepository.GetPlannedAmountsByInvestmentAsync(
            userId, year, month, cancellationToken);
        var plannedThisMonth = Money.Round(investments.Sum(investment => planned.GetValueOrDefault(investment.Id)));
        var contributedThisMonth = Money.Round(investments.Sum(
            investment => InvestmentMovementMath.ContributionsInMonth(investment, year, month)));

        var inflationPercent = await ResolveInflationPercentAsync(investments, year, month, cancellationToken);
        decimal? realReturnPercent = returnPercent is not null && inflationPercent is not null
            ? returnCalculator.RealReturnPercent(returnPercent.Value, inflationPercent.Value)
            : null;

        var insights = insightGenerator.Generate(
            holdings,
            byClass,
            contributedThisMonth,
            plannedThisMonth,
            seriesBuilder.ContributionStreak(investments, year, month),
            returnCalculator.PortfolioMonthReturnPercent(investments, year, month));

        return new PortfolioOverviewDto(
            investments.Count,
            totalNetInvested,
            totalCurrentValue,
            totalResult,
            returnPercent,
            isEstimated,
            byClass,
            byType,
            holdings,
            contributedThisMonth,
            plannedThisMonth,
            realReturnPercent,
            inflationPercent is not null,
            insights);
    }

    private async Task<decimal?> ResolveInflationPercentAsync(
        IReadOnlyList<Domain.Entities.Investment> investments,
        int year,
        int month,
        CancellationToken cancellationToken)
    {
        var first = InvestmentMovementMath.FirstActivity(investments);
        if (first is null)
            return null;

        var inflation = await inflationProvider.GetIndicesAsync(cancellationToken);
        if (!inflation.Available)
            return null;

        var startIndex = LatestIndexAtOrBefore(inflation.Indices, first.Value.Year, first.Value.Month);
        var endIndex = LatestIndexAtOrBefore(inflation.Indices, year, month);
        if (startIndex is null or 0m || endIndex is null)
            return null;

        return Money.Round((endIndex.Value / startIndex.Value - 1m) * 100m);
    }

    private static decimal? LatestIndexAtOrBefore(
        IReadOnlyDictionary<(int Year, int Month), decimal> indices, int year, int month)
    {
        var candidates = indices
            .Where(pair => !Competence.IsBefore(year, month, pair.Key.Year, pair.Key.Month))
            .ToList();
        if (candidates.Count == 0)
            return null;

        return candidates
            .OrderByDescending(pair => pair.Key.Year)
            .ThenByDescending(pair => pair.Key.Month)
            .First()
            .Value;
    }
}
