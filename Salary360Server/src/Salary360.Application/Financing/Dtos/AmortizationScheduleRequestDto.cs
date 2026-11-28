using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Dtos;

public sealed record AmortizationScheduleRequestDto(
    decimal Principal,
    int TermMonths,
    decimal MonthlyRate,
    decimal InsurancePercentPerMonth,
    decimal MonthlyFee,
    AmortizationSystem System,
    IReadOnlyList<FinancingExtraPaymentInputDto>? Extras = null,
    int? FirstYear = null,
    int? FirstMonth = null);
