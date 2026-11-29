using Salary360.Application.Investments.Dtos;
using Salary360.Application.Investments.Interfaces;

namespace Salary360.Application.Investments.Services;

public sealed class PortfolioInsightGenerator : IPortfolioInsightGenerator
{
    public IReadOnlyList<PortfolioInsightDto> Generate(
        IReadOnlyList<PortfolioHoldingShareDto> holdings,
        IReadOnlyList<PortfolioCompositionSliceDto> classSlices,
        decimal contributedThisMonth,
        decimal plannedThisMonth,
        int contributionStreakMonths,
        decimal? currentMonthReturnPercent)
    {
        var insights = new List<PortfolioInsightDto>(PortfolioInsightConstants.MaxInsights);

        if (currentMonthReturnPercent is < 0m)
            Add(insights, "negative_month_return", ("percent", currentMonthReturnPercent.Value));

        var topHolding = holdings.OrderByDescending(holding => holding.SharePercent).FirstOrDefault();
        if (holdings.Count >= 2
            && topHolding is not null
            && topHolding.SharePercent / 100m >= PortfolioInsightConstants.ConcentrationThreshold)
        {
            Add(insights, "portfolio_concentration",
                ("name", topHolding.Name),
                ("percent", topHolding.SharePercent));
        }

        var topClass = classSlices.OrderByDescending(slice => slice.SharePercent).FirstOrDefault();
        if (topClass is not null
            && topClass.SharePercent / 100m >= PortfolioInsightConstants.SingleClassThreshold)
        {
            Add(insights, "single_class_portfolio",
                ("class", topClass.Key),
                ("percent", topClass.SharePercent));
        }

        if (holdings.Count > 0)
        {
            if (contributedThisMonth <= 0m)
            {
                Add(insights, "no_contribution_this_month", ("planned", plannedThisMonth));
            }
            else if (plannedThisMonth > 0m && contributedThisMonth < plannedThisMonth)
            {
                Add(insights, "contribution_below_planned",
                    ("planned", plannedThisMonth),
                    ("contributed", contributedThisMonth),
                    ("difference", plannedThisMonth - contributedThisMonth));
            }
        }

        if (contributionStreakMonths >= InvestmentLimits.ContributionStreakMinimumMonths)
            Add(insights, "contribution_streak", ("months", contributionStreakMonths));

        return insights.Take(PortfolioInsightConstants.MaxInsights).ToList();
    }

    private static void Add(
        List<PortfolioInsightDto> insights,
        string code,
        params (string Key, object Value)[] parameters)
    {
        if (insights.Count >= PortfolioInsightConstants.MaxInsights || insights.Any(insight => insight.Code == code))
            return;

        insights.Add(new PortfolioInsightDto(
            code,
            parameters.ToDictionary(pair => pair.Key, pair => pair.Value)));
    }
}
