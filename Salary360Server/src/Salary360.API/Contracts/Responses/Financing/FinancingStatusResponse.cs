namespace Salary360.API.Contracts.Responses.Financing;

public sealed record FinancingStatusResponse(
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
