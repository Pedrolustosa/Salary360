namespace Salary360.API.Contracts.Responses.Financing;

public sealed record AmortizationScheduleRowResponse(
    int Number,
    int? Year,
    int? Month,
    decimal Amortization,
    decimal Interest,
    decimal Insurance,
    decimal Fee,
    decimal ExtraAmount,
    decimal TotalInstallment,
    decimal ClosingBalance);
