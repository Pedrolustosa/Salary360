using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Requests.Financing;

public sealed record UpsertFinancingProposalRequest(
    string Institution,
    AmortizationSystem AmortizationSystem,
    RateKind RateKind,
    decimal RatePercent,
    decimal InsurancePercentPerMonth,
    decimal MonthlyFee,
    string? Notes,
    IReadOnlyList<FinancingCostRequest>? Costs);
