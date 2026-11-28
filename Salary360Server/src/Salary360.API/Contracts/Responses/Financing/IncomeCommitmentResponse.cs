namespace Salary360.API.Contracts.Responses.Financing;

public sealed record IncomeCommitmentResponse(
    decimal? NetSalary,
    decimal? FirstInstallment,
    decimal? CommitmentPercent,
    decimal RecommendedLimitPercent,
    bool? ExceedsRecommended);
