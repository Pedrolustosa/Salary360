namespace Salary360.Application.Financing.Dtos;

public sealed record FinancingPlanComparisonDto(
    IReadOnlyList<FinancingProposalRankingDto> Rankings,
    decimal? CetDifferenceBestVsWorst,
    decimal? TotalCostDifferenceBestVsWorst,
    IReadOnlyList<FinancingInsightDto> Insights,
    IReadOnlyList<DownPaymentScenarioPointDto> DownPaymentScenarios);
