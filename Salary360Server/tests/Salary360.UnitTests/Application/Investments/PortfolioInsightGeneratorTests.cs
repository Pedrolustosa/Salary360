using Salary360.Application.Investments;
using Salary360.Application.Investments.Dtos;
using Salary360.Application.Investments.Enums;
using Salary360.Application.Investments.Services;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Investments;

public sealed class PortfolioInsightGeneratorTests
{
    private readonly PortfolioInsightGenerator generator = new();

    [Fact]
    public void Generate_NegativeMonthReturn_AtBoundary()
    {
        var insights = generator.Generate([], [], 0m, 0m, 0, -0.01m);
        Assert.Contains(insights, insight => insight.Code == "negative_month_return");

        var none = generator.Generate([], [], 0m, 0m, 0, 0m);
        Assert.DoesNotContain(none, insight => insight.Code == "negative_month_return");
    }

    [Fact]
    public void Generate_PortfolioConcentration_AtFiftyPercent()
    {
        var holdings = new[]
        {
            Holding("A", 50m),
            Holding("B", 50m)
        };

        var at = generator.Generate(holdings, [], 10m, 10m, 0, null);
        Assert.Contains(at, insight => insight.Code == "portfolio_concentration");

        var below = generator.Generate(
            [Holding("A", 49.99m), Holding("B", 30m), Holding("C", 20.01m)], [], 10m, 10m, 0, null);
        Assert.DoesNotContain(below, insight => insight.Code == "portfolio_concentration");
    }

    [Fact]
    public void Generate_SingleClass_AtNinetyPercent()
    {
        var at = generator.Generate([], [Slice("FixedIncome", 90m)], 10m, 10m, 0, null);
        Assert.Contains(at, insight => insight.Code == "single_class_portfolio");

        var below = generator.Generate([], [Slice("FixedIncome", 89.99m)], 10m, 10m, 0, null);
        Assert.DoesNotContain(below, insight => insight.Code == "single_class_portfolio");
    }

    [Fact]
    public void Generate_ContributionInsights_AndStreakBoundary()
    {
        var holdings = new[] { Holding("A", 100m) };

        var none = generator.Generate(holdings, [], 0m, 200m, 0, null);
        Assert.Contains(none, insight => insight.Code == "no_contribution_this_month");

        var below = generator.Generate(holdings, [], 50m, 100m, 0, null);
        Assert.Contains(below, insight => insight.Code == "contribution_below_planned");

        var streakYes = generator.Generate(holdings, [], 10m, 10m, InvestmentLimits.ContributionStreakMinimumMonths, null);
        Assert.Contains(streakYes, insight => insight.Code == "contribution_streak");

        var streakNo = generator.Generate(
            holdings, [], 10m, 10m, InvestmentLimits.ContributionStreakMinimumMonths - 1, null);
        Assert.DoesNotContain(streakNo, insight => insight.Code == "contribution_streak");
    }

    private static PortfolioHoldingShareDto Holding(string name, decimal share)
        => new(
            Guid.NewGuid(),
            name,
            InvestmentType.Stocks,
            InvestmentClass.VariableIncome,
            CategoryColor.Blue,
            CategoryIcon.Sparkles,
            share,
            share);

    private static PortfolioCompositionSliceDto Slice(string key, decimal share)
        => new(key, share, share);
}
