namespace Salary360.Application.Financing.Dtos;

public sealed record FinancingOverviewDto(
    decimal TotalOutstandingBalance,
    decimal NextInstallmentsTotal,
    decimal? PercentOfNetSalary,
    decimal? NetSalary,
    int ContractedPlansCount);
