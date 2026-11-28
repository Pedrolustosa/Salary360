namespace Salary360.Application.Financing.Dtos;

public sealed record SimulationResultDto(
    decimal AssetValue,
    decimal DownPayment,
    decimal FinancedAmount,
    decimal UpfrontCosts,
    IReadOnlyList<SystemSimulationSummaryDto> Systems,
    FinancingComparisonDto? Comparison,
    IReadOnlyList<FinancingInsightDto> Insights,
    IncomeCommitmentDto? IncomeCommitment);
