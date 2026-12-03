using Salary360.Application.Alerts.Dtos;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Domain.Enums;

namespace Salary360.Application.Alerts.Queries;

public sealed record ListAlertsQuery(
    AlertStatus? Status,
    AlertCategory? Category,
    AlertSeverity? Severity,
    bool UnreadOnly,
    int Page,
    int PageSize) : IQuery<PagedAlertsDto>;