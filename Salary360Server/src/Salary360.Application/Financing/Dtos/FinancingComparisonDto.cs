using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Dtos;

public sealed record FinancingComparisonDto(
    AmortizationSystem? CheaperTotalCost,
    AmortizationSystem? LowerFirstInstallment,
    int? SacCrossoverMonth,
    decimal? TotalCostDifference,
    decimal? FirstInstallmentDifference);
