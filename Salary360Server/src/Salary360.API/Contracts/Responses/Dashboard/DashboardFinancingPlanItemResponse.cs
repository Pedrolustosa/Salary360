namespace Salary360.API.Contracts.Responses.Dashboard;

public sealed record DashboardFinancingPlanItemResponse(
    Guid PlanId,
    string Name,
    decimal OutstandingBalance,
    decimal? CurrentMonthInstallment,
    int? NextInstallmentYear,
    int? NextInstallmentMonth,
    decimal? PercentOfNet);