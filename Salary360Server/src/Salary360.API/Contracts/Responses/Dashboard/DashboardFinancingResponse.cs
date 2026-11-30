namespace Salary360.API.Contracts.Responses.Dashboard;

public sealed record DashboardFinancingResponse(
    decimal TotalOutstandingBalance,
    decimal MonthInstallmentsTotal,
    decimal? PercentOfNetSalary,
    IReadOnlyList<DashboardFinancingPlanItemResponse> Plans);