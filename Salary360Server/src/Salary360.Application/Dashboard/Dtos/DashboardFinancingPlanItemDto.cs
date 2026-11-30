namespace Salary360.Application.Dashboard.Dtos;

public sealed record DashboardFinancingPlanItemDto(
    Guid PlanId,
    string Name,
    decimal OutstandingBalance,
    decimal? CurrentMonthInstallment,
    int? NextInstallmentYear,
    int? NextInstallmentMonth,
    decimal? PercentOfNet);