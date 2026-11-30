namespace Salary360.Application.Dashboard.Dtos;

public sealed record DashboardCashFlowPointDto(
    int Year,
    int Month,
    decimal? NetAmount,
    decimal? ExpensesTotal,
    decimal? PlannedSavings,
    decimal? FreeAmount);