namespace Salary360.Application.Financing.Dtos;

public sealed record ContractedFinancingSnapshotDto(
    decimal TotalOutstandingBalance,
    decimal NextInstallmentsTotal,
    decimal? PercentOfNetSalary,
    decimal? NetSalary,
    int ContractedPlansCount,
    IReadOnlyList<ContractedFinancingPlanSnapshotItemDto> Plans);