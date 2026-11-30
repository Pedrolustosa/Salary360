namespace Salary360.API.Contracts.Responses.Dashboard;

public sealed record DashboardCashFlowPointResponse(
    int Year,
    int Month,
    decimal? NetAmount,
    decimal? ExpensesTotal,
    decimal? PlannedSavings,
    decimal? FreeAmount);