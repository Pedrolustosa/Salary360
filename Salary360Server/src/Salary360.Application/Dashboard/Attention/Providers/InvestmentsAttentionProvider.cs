using Salary360.Application.Common;
using Salary360.Application.Dashboard.Attention;
using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Investments;
using Salary360.Application.Investments.Interfaces;
using Salary360.Domain.Enums;

namespace Salary360.Application.Dashboard.Attention.Providers;

public sealed class InvestmentsAttentionProvider(IPortfolioOverviewReader portfolioReader) : IAttentionProvider
{
    public int GetOrder() => 60;

    public string GetRequiredPermission() => AppPermissions.Investments.View;

    public async Task<IReadOnlyList<AttentionItemDto>> GetAsync(
        AttentionContext context, CancellationToken cancellationToken = default)
    {
        var portfolio = await portfolioReader.GetAsync(context.UserId, cancellationToken);
        if (portfolio.InvestmentCount == 0)
            return [];

        var items = new List<AttentionItemDto>();
        if (portfolio.InvestmentCount > 0 && portfolio.ContributedThisMonth <= 0m)
        {
            const string code = "no_investment_contribution";
            if (!AttentionAlertsWait.ShouldDefer(context, code))
            {
                items.Add(new AttentionItemDto(
                    code,
                    AttentionSeverity.Warning,
                    GetOrder(),
                    new Dictionary<string, object> { ["planned"] = portfolio.PlannedThisMonth },
                    $"{code}:{context.Year}-{context.Month:D2}",
                    AlertCategory.Investments,
                    "investments",
                    null));
            }
        }

        var topHolding = portfolio.Holdings.OrderByDescending(holding => holding.SharePercent).FirstOrDefault();
        if (portfolio.Holdings.Count >= 2
            && topHolding is not null
            && topHolding.SharePercent / 100m >= PortfolioInsightConstants.ConcentrationThreshold)
        {
            const string code = "portfolio_concentration";
            items.Add(new AttentionItemDto(
                code,
                AttentionSeverity.Info,
                GetOrder(),
                new Dictionary<string, object>
                {
                    ["name"] = topHolding.Name,
                    ["percent"] = topHolding.SharePercent
                },
                $"{code}:{topHolding.InvestmentId}",
                AlertCategory.Investments,
                "investments",
                null));
        }

        return items;
    }
}