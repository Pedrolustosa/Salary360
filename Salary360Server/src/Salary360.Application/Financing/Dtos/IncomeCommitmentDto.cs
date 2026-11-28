namespace Salary360.Application.Financing.Dtos;

public sealed record IncomeCommitmentDto(
    decimal? NetSalary,
    decimal? FirstInstallment,
    decimal? CommitmentPercent,
    decimal RecommendedLimitPercent,
    bool? ExceedsRecommended);
