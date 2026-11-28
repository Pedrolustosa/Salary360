namespace Salary360.API.Contracts.Responses.Financing;

public sealed record FinancingOverviewResponse(
    decimal TotalOutstandingBalance,
    decimal NextInstallmentsTotal,
    decimal? PercentOfNetSalary,
    decimal? NetSalary,
    int ContractedPlansCount);
