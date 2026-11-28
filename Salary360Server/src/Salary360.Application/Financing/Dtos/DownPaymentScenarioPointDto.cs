namespace Salary360.Application.Financing.Dtos;

public sealed record DownPaymentScenarioPointDto(
    decimal DownPaymentPercent,
    decimal DownPaymentAmount,
    decimal FinancedAmount,
    decimal FirstInstallment);
