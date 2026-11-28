using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Dtos;

public sealed record DownPaymentScenarioRequestDto(
    decimal AssetValue,
    decimal MinPercent,
    decimal MaxPercent,
    decimal StepPercent,
    int TermMonths,
    AmortizationSystem System,
    RateKind RateKind,
    decimal RatePercent,
    decimal InsurancePercentPerMonth,
    decimal MonthlyFee);
