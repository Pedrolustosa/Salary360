using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Responses.Financing;

public sealed record FinancingProposalSummaryResponse(
    Guid Id,
    string Institution,
    AmortizationSystem AmortizationSystem,
    RateKind RateKind,
    decimal RatePercent,
    decimal InsurancePercentPerMonth,
    decimal MonthlyFee,
    string? Notes,
    IReadOnlyList<FinancingCostResponse> Costs,
    decimal FirstInstallment,
    decimal CetAnnual,
    decimal TotalCost);
