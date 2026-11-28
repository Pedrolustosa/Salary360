namespace Salary360.API.Contracts.Responses.Financing;

public sealed record SimulationResultResponse(
    decimal AssetValue,
    decimal DownPayment,
    decimal FinancedAmount,
    decimal UpfrontCosts,
    IReadOnlyList<SystemSimulationSummaryResponse> Systems,
    FinancingComparisonResponse? Comparison,
    IReadOnlyList<FinancingInsightResponse> Insights,
    IncomeCommitmentResponse? IncomeCommitment);
