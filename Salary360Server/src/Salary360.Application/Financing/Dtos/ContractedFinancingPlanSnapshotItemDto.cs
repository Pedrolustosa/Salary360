namespace Salary360.Application.Financing.Dtos;

public sealed record ContractedFinancingPlanSnapshotItemDto(
    Guid PlanId,
    string Name,
    decimal OutstandingBalance,
    decimal? CurrentMonthInstallment,
    int? NextInstallmentYear,
    int? NextInstallmentMonth,
    int? EstimatedEndYear,
    int? EstimatedEndMonth,
    decimal? PercentOfNet);