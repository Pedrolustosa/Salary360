using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Dtos;

public sealed record FinancingSimulationRequestDto(
    decimal AssetValue,
    decimal DownPayment,
    int TermMonths,
    AmortizationSystem System,
    RateKind RateKind,
    decimal RatePercent,
    decimal InsurancePercentPerMonth,
    decimal MonthlyFee,
    IReadOnlyList<FinancingCostInputDto> Costs,
    IReadOnlyList<FinancingExtraPaymentInputDto> Extras,
    int? FirstInstallmentYear = null,
    int? FirstInstallmentMonth = null);
