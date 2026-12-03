using Salary360.Application.Alerts.Dtos;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Enums;

namespace Salary360.Application.Alerts.Queries;

public sealed class GetAlertsSummaryQueryHandler(
    IUserAlertRepository repository,
    ICurrentUser currentUser,
    TimeProvider time) : IQueryHandler<GetAlertsSummaryQuery, AlertsSummaryDto>
{
    public async Task<AlertsSummaryDto> HandleAsync(
        GetAlertsSummaryQuery request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var now = time.GetUtcNow().UtcDateTime;
        var alerts = await repository.ListByUserAsync(userId, cancellationToken);

        var active = alerts.Where(alert => alert.DeriveStatus(now) == AlertStatus.Active).ToList();
        var snoozed = alerts.Count(alert => alert.DeriveStatus(now) == AlertStatus.Snoozed);
        var unread = active.Count(alert => alert.ReadAtUtc is null);

        return new AlertsSummaryDto(
            active.Count,
            unread,
            active.Count(alert => alert.Severity == AlertSeverity.Critical),
            active.Count(alert => alert.Severity == AlertSeverity.Warning),
            snoozed);
    }
}