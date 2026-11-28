namespace Salary360.API.Contracts.Responses.Financing;

public sealed record FinancingPlanComparisonResponse(
    IReadOnlyList<FinancingProposalRankingResponse> Rankings,
    decimal? CetDifferenceBestVsWorst,
    decimal? TotalCostDifferenceBestVsWorst,
    IReadOnlyList<FinancingInsightResponse> Insights,
    IReadOnlyList<DownPaymentScenarioPointResponse> DownPaymentScenarios);
