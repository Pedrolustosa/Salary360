using Salary360.Application.Financing.Interfaces;
using Salary360.Application.Investments.Dtos;
using Salary360.Application.Investments.Interfaces;
using Salary360.Domain.Common;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.Application.Investments.Services;

public sealed class InvestmentProjectionCalculator(IRateCalculator rateCalculator) : IInvestmentProjectionCalculator
{
    public InvestmentProjectionDto Calculate(
        decimal startValue,
        decimal monthlyContribution,
        decimal annualRatePercent,
        int horizonMonths,
        int startYear,
        int startMonth)
    {
        var spread = PortfolioInsightConstants.ProjectionRateSpreadPercent;
        var baseRate = annualRatePercent;
        var conservativeRate = Math.Max(InvestmentLimits.MinAnnualRatePercent, annualRatePercent - spread);
        var optimisticRate = annualRatePercent + spread;
        var totalContributed = Money.Round(monthlyContribution * horizonMonths);

        var scenarios = new List<InvestmentProjectionScenarioDto>
        {
            BuildScenario("base", baseRate, startValue, monthlyContribution, horizonMonths, totalContributed),
            BuildScenario("conservative", conservativeRate, startValue, monthlyContribution, horizonMonths, totalContributed),
            BuildScenario("optimistic", optimisticRate, startValue, monthlyContribution, horizonMonths, totalContributed)
        };

        var series = new List<InvestmentProjectionPointDto>(horizonMonths);
        var origin = new DateOnly(startYear, startMonth, 1);
        for (var month = 1; month <= horizonMonths; month++)
        {
            var date = origin.AddMonths(month);
            series.Add(new InvestmentProjectionPointDto(
                date.Year,
                date.Month,
                FutureValue(startValue, monthlyContribution, conservativeRate, month),
                FutureValue(startValue, monthlyContribution, baseRate, month),
                FutureValue(startValue, monthlyContribution, optimisticRate, month),
                Money.Round(monthlyContribution * month)));
        }

        return new InvestmentProjectionDto(
            Money.Round(startValue),
            Money.Round(monthlyContribution),
            horizonMonths,
            scenarios,
            series);
    }

    public decimal FutureValue(decimal startValue, decimal monthlyContribution, decimal annualRatePercent, int months)
    {
        if (months <= 0)
            return Money.Round(startValue);

        try
        {
            var monthlyRate = rateCalculator.ToMonthlyRate(annualRatePercent, RateKind.Annual);
            if (monthlyRate == 0m)
                return Cap(startValue + monthlyContribution * months);

            var growth = rateCalculator.Power(1m + monthlyRate, months);
            var value = startValue * growth + monthlyContribution * ((growth - 1m) / monthlyRate);
            return Cap(value);
        }
        catch (OverflowException)
        {
            return InvestmentLimits.ProjectionValueCap;
        }
    }

    public decimal AverageNetContribution(IReadOnlyList<Investment> investments, int year, int month, int months)
    {
        if (months <= 0 || investments.Count == 0)
            return 0m;

        var cursor = new DateOnly(year, month, 1);
        var total = 0m;
        for (var index = 0; index < months; index++)
        {
            var current = cursor;
            total += investments.Sum(investment => InvestmentMovementMath.NetFlowsInMonth(investment, current.Year, current.Month));
            cursor = cursor.AddMonths(-1);
        }

        var average = Money.Round(total / months);
        return average < 0m ? 0m : average;
    }

    private InvestmentProjectionScenarioDto BuildScenario(
        string key,
        decimal annualRatePercent,
        decimal startValue,
        decimal monthlyContribution,
        int horizonMonths,
        decimal totalContributed)
    {
        var finalValue = FutureValue(startValue, monthlyContribution, annualRatePercent, horizonMonths);
        return new InvestmentProjectionScenarioDto(
            key,
            annualRatePercent,
            finalValue,
            totalContributed,
            Money.Round(finalValue - startValue - totalContributed));
    }

    private static decimal Cap(decimal value)
        => Math.Min(InvestmentLimits.ProjectionValueCap, Money.Round(value));
}
