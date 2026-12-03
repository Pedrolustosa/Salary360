using Salary360.Domain.Enums;

namespace Salary360.Application.Alerts.Dtos;

public sealed record AlertsSummaryDto(
    int ActiveCount,
    int UnreadCount,
    int CriticalCount,
    int WarningCount,
    int SnoozedCount);