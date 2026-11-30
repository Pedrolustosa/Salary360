using Salary360.Application.Dashboard.Enums;

namespace Salary360.API.Contracts.Responses.Dashboard;

public sealed record DashboardSummaryResponse(
    int Year,
    int Month,
    bool HasSalary,
    decimal? NetAmount,
    decimal? ExpensesTotal,
    decimal? CommittedPercent,
    decimal? PlannedSavings,
    decimal? FreeAmount,
    AllocationSituation? AllocationSituation,
    bool HasAllocation,
    decimal? InvestedCurrentValue,
    decimal? PortfolioResult,
    decimal? OutstandingBalance,
    decimal? MonthInstallmentsTotal);