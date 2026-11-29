using Salary360.Application.Investments.Enums;
using Salary360.Application.Investments.Services;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Investments;

public sealed class PortfolioCompositionCalculatorTests
{
    private readonly PortfolioCompositionCalculator calculator = new();

    [Fact]
    public void ByClass_ByType_AndHoldingShares_SplitTotals()
    {
        var fixedIncome = Create("CDB", InvestmentType.FixedIncome, 600m);
        var stocks = Create("Ações", InvestmentType.Stocks, 400m);

        var byClass = calculator.ByClass([fixedIncome, stocks]);
        var byType = calculator.ByType([fixedIncome, stocks]);
        var holdings = calculator.HoldingShares([fixedIncome, stocks]);

        Assert.Equal(2, byClass.Count);
        Assert.Contains(byClass, slice => slice.Key == InvestmentClass.FixedIncome.ToString() && slice.SharePercent == 60m);
        Assert.Contains(byClass, slice => slice.Key == InvestmentClass.VariableIncome.ToString() && slice.SharePercent == 40m);
        Assert.Equal(2, byType.Count);
        Assert.Equal(60m, holdings[0].SharePercent);
        Assert.Equal(fixedIncome.Id, holdings[0].InvestmentId);
    }

    [Fact]
    public void HoldingShares_IgnoresZeroValue()
    {
        var empty = Create("Empty", InvestmentType.Other, 0m);
        Assert.Empty(calculator.HoldingShares([empty]));
    }

    private static Investment Create(string name, InvestmentType type, decimal value)
    {
        var investment = new Investment(
            Guid.NewGuid(), name, type, null, CategoryColor.Blue, CategoryIcon.Banknotes, null, DateTime.UtcNow);
        if (value > 0m)
        {
            investment.AddMovement(MovementKind.Contribution, value, 2024, 1, null, DateTime.UtcNow);
            investment.SetValuation(2024, 1, value, DateTime.UtcNow);
        }

        return investment;
    }
}
