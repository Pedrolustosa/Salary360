namespace Salary360.Application.Dashboard.Dtos;

public sealed record DashboardFinancingDto(
    decimal TotalOutstandingBalance,
    decimal MonthInstallmentsTotal,
    decimal? PercentOfNetSalary,
    IReadOnlyList<DashboardFinancingPlanItemDto> Plans);