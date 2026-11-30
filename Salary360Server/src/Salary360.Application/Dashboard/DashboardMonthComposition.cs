using Salary360.Application.Dashboard.Enums;
using Salary360.Domain.Common;

namespace Salary360.Application.Dashboard;

public static class DashboardMonthComposition
{
    public static decimal PlannedSavings(decimal totalAllocated)
        => totalAllocated;

    public static decimal? FreeAmount(decimal net, decimal expensesTotal, decimal plannedSavings, bool hasSalary)
    {
        if (!hasSalary)
            return null;

        return Money.Round(net - expensesTotal - plannedSavings);
    }

    public static AllocationSituation? Situation(decimal? freeAmount)
    {
        if (freeAmount is null)
            return null;

        if (freeAmount == 0m)
            return AllocationSituation.Balanced;

        return freeAmount > 0m ? AllocationSituation.Surplus : AllocationSituation.Deficit;
    }
}