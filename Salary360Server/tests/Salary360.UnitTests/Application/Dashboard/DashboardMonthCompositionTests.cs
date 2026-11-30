using Salary360.Application.Dashboard;
using Salary360.Application.Dashboard.Enums;
using Salary360.Domain.Common;

namespace Salary360.UnitTests.Application.Dashboard;

public sealed class DashboardMonthCompositionTests
{
    [Fact]
    public void PlannedSavings_ReturnsTotalAllocated()
        => Assert.Equal(1200m, DashboardMonthComposition.PlannedSavings(1200m));

    [Fact]
    public void FreeAmount_WithoutSalary_ReturnsNull()
        => Assert.Null(DashboardMonthComposition.FreeAmount(5000m, 1000m, 500m, false));

    [Fact]
    public void FreeAmount_WithSalary_RoundsNetMinusExpensesMinusPlanned()
        => Assert.Equal(Money.Round(5000m - 3200m - 800m),
            DashboardMonthComposition.FreeAmount(5000m, 3200m, 800m, true));

    [Fact]
    public void Situation_MapsBalancedSurplusDeficit()
    {
        Assert.Null(DashboardMonthComposition.Situation(null));
        Assert.Equal(AllocationSituation.Balanced, DashboardMonthComposition.Situation(0m));
        Assert.Equal(AllocationSituation.Surplus, DashboardMonthComposition.Situation(50m));
        Assert.Equal(AllocationSituation.Deficit, DashboardMonthComposition.Situation(-0.01m));
    }
}