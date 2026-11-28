using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Interfaces;
using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Services;

public sealed class FinancingComparer : IFinancingComparer
{
    public FinancingComparisonDto Compare(
        SystemSimulationSummaryDto? sac,
        SystemSimulationSummaryDto? price)
    {
        if (sac is null || price is null)
        {
            return new FinancingComparisonDto(null, null, null, null, null);
        }

        AmortizationSystem? cheaperTotal = null;
        decimal? totalDiff = Money.Round(Math.Abs(sac.TotalPaid - price.TotalPaid));
        if (sac.TotalPaid < price.TotalPaid)
            cheaperTotal = AmortizationSystem.Sac;
        else if (price.TotalPaid < sac.TotalPaid)
            cheaperTotal = AmortizationSystem.Price;

        AmortizationSystem? lowerFirst = null;
        decimal? firstDiff = Money.Round(Math.Abs(sac.FirstInstallment - price.FirstInstallment));
        if (sac.FirstInstallment < price.FirstInstallment)
            lowerFirst = AmortizationSystem.Sac;
        else if (price.FirstInstallment < sac.FirstInstallment)
            lowerFirst = AmortizationSystem.Price;

        int? crossover = null;
        var sacRows = sac.Schedule.Schedule;
        var priceRows = price.Schedule.BaselineSchedule ?? price.Schedule.Schedule;
        var sacCompare = sac.Schedule.BaselineSchedule ?? sacRows;
        var count = Math.Min(sacCompare.Count, priceRows.Count);

        for (var i = 0; i < count; i++)
        {
            if (sacCompare[i].TotalInstallment < priceRows[i].TotalInstallment)
            {
                crossover = sacCompare[i].Number;
                break;
            }
        }

        return new FinancingComparisonDto(cheaperTotal, lowerFirst, crossover, totalDiff, firstDiff);
    }
}
