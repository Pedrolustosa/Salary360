namespace Salary360.Application.Financing.Dtos;

public sealed record AmortizationScheduleRowDto(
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
