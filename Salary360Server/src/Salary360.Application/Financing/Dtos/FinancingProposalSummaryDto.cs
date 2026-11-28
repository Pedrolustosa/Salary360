using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Dtos;

public sealed record FinancingProposalSummaryDto(
    Guid Id,
    string Institution,
    AmortizationSystem AmortizationSystem,
    RateKind RateKind,
    decimal RatePercent,
    decimal InsurancePercentPerMonth,
    decimal MonthlyFee,
    string? Notes,
    IReadOnlyList<FinancingCostDto> Costs,
    decimal FirstInstallment,
    decimal CetAnnual,
    decimal TotalCost);
