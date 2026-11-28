namespace Salary360.Application.Financing.Dtos;

public sealed record FinancingStatusDto(
    int PaidInstallments,
    int RemainingInstallments,
    decimal OutstandingBalance,
    decimal? NextInstallmentAmount,
    int? NextInstallmentYear,
    int? NextInstallmentMonth,
    decimal TotalPaid,
    decimal RemainingInterest,
    int? EstimatedEndYear,
    int? EstimatedEndMonth,
    decimal? ExtrasInterestSaved);
