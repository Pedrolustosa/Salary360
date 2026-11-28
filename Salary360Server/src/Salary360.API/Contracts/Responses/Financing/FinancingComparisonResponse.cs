using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Responses.Financing;

public sealed record FinancingComparisonResponse(
    AmortizationSystem? CheaperTotalCost,
    AmortizationSystem? LowerFirstInstallment,
    int? SacCrossoverMonth,
    decimal? TotalCostDifference,
    decimal? FirstInstallmentDifference);
