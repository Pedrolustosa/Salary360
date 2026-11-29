using Salary360.Application.Investments.Enums;
using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Responses.Investments;

public sealed record InvestmentListItemResponse(
    Guid Id,
    string Name,
    InvestmentType Type,
    InvestmentClass Class,
    string? Institution,
    CategoryColor ColorKey,
    CategoryIcon IconKey,
    bool IsArchived,
    decimal NetInvested,
    decimal CurrentValue,
    int? ValueAsOfYear,
    int? ValueAsOfMonth,
    bool IsEstimatedFromCost,
    decimal Result,
    decimal? ReturnPercent,
    decimal? ShareOfPortfolioPercent,
    decimal PlannedThisMonth,
    decimal ContributedThisMonth,
    decimal PendingThisMonth,
    string? Notes,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
