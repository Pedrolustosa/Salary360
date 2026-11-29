using Salary360.Application.Investments.Dtos;
using Salary360.Application.Investments.Interfaces;
using Salary360.Domain.Common;
using Salary360.Domain.Entities;

namespace Salary360.Application.Investments.Services;

public sealed class PortfolioCompositionCalculator : IPortfolioCompositionCalculator
{
    public IReadOnlyList<PortfolioCompositionSliceDto> ByClass(IReadOnlyList<Investment> investments)
        => Group(investments, investment => InvestmentClassMap.For(investment.Type).ToString());

    public IReadOnlyList<PortfolioCompositionSliceDto> ByType(IReadOnlyList<Investment> investments)
        => Group(investments, investment => investment.Type.ToString());

    public IReadOnlyList<PortfolioHoldingShareDto> HoldingShares(IReadOnlyList<Investment> investments)
    {
        var holdings = investments.Where(investment => investment.CurrentValue > 0m).ToList();
        var total = holdings.Sum(investment => investment.CurrentValue);

        return holdings
            .OrderByDescending(investment => investment.CurrentValue)
            .ThenBy(investment => investment.Name, StringComparer.OrdinalIgnoreCase)
            .Select(investment => new PortfolioHoldingShareDto(
                investment.Id,
                investment.Name,
                investment.Type,
                InvestmentClassMap.For(investment.Type),
                investment.ColorKey,
                investment.IconKey,
                investment.CurrentValue,
                SharePercent(investment.CurrentValue, total)))
            .ToList();
    }

    private static IReadOnlyList<PortfolioCompositionSliceDto> Group(
        IReadOnlyList<Investment> investments, Func<Investment, string> keySelector)
    {
        var holdings = investments.Where(investment => investment.CurrentValue > 0m).ToList();
        var total = holdings.Sum(investment => investment.CurrentValue);

        return holdings
            .GroupBy(keySelector)
            .Select(group =>
            {
                var value = Money.Round(group.Sum(investment => investment.CurrentValue));
                return new PortfolioCompositionSliceDto(group.Key, value, SharePercent(value, total));
            })
            .OrderByDescending(slice => slice.Value)
            .ThenBy(slice => slice.Key, StringComparer.Ordinal)
            .ToList();
    }

    private static decimal SharePercent(decimal value, decimal total)
        => total <= 0m ? 0m : Money.Round(value / total * 100m);
}
