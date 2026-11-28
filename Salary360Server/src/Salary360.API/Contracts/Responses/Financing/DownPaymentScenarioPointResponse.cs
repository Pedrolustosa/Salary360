namespace Salary360.API.Contracts.Responses.Financing;

public sealed record DownPaymentScenarioPointResponse(
    decimal DownPaymentPercent,
    decimal DownPaymentAmount,
    decimal FinancedAmount,
    decimal FirstInstallment);
