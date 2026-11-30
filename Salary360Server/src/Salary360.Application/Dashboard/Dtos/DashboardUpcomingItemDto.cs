using Salary360.Application.Dashboard.Enums;

namespace Salary360.Application.Dashboard.Dtos;

public sealed record DashboardUpcomingItemDto(
    UpcomingItemKind Kind,
    string Name,
    string? CategoryName,
    int? DueYear,
    int? DueMonth,
    int? DueDay,
    decimal Amount,
    bool IsOverdue,
    Guid? ExpenseId,
    Guid? FinancingPlanId);