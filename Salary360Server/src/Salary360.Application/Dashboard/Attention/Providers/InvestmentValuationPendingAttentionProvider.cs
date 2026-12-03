using Salary360.Application.Common;
using Salary360.Application.Dashboard.Attention;
using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Enums;

namespace Salary360.Application.Dashboard.Attention.Providers;

public sealed class InvestmentValuationPendingAttentionProvider(IInvestmentRepository investmentRepository)
    : IAttentionProvider
{
    public int GetOrder() => 65;

    public string GetRequiredPermission() => AppPermissions.Investments.View;

    public async Task<IReadOnlyList<AttentionItemDto>> GetAsync(
        AttentionContext context, CancellationToken cancellationToken = default)
    {
        const string code = "investment_valuation_pending";
        if (AttentionAlertsWait.ShouldDefer(context, code))
            return [];

        var investments = await investmentRepository.ListForPortfolioAsync(
            context.UserId, includeArchived: false, cancellationToken);
        var items = new List<AttentionItemDto>();
        foreach (var investment in investments)
        {
            if (investment.NetInvested <= 0m)
                continue;

            var hasValuation = investment.Valuations.Any(valuation =>
                valuation.Year == context.Year && valuation.Month == context.Month);
            if (hasValuation)
                continue;

            items.Add(new AttentionItemDto(
                code,
                AttentionSeverity.Warning,
                GetOrder(),
                new Dictionary<string, object>
                {
                    ["id"] = investment.Id,
                    ["name"] = investment.Name
                },
                $"{code}:{investment.Id}:{context.Year}-{context.Month:D2}",
                AlertCategory.Investments,
                "investments",
                null));
        }

        return items;
    }
}