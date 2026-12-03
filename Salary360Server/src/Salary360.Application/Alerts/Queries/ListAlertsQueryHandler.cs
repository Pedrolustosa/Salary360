using Salary360.Application.Alerts;
using Salary360.Application.Alerts.Dtos;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;

namespace Salary360.Application.Alerts.Queries;

public sealed class ListAlertsQueryHandler(
    IUserAlertRepository repository,
    ICurrentUser currentUser,
    TimeProvider time) : IQueryHandler<ListAlertsQuery, PagedAlertsDto>
{
    public async Task<PagedAlertsDto> HandleAsync(
        ListAlertsQuery request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var now = time.GetUtcNow().UtcDateTime;
        var status = request.Status ?? Domain.Enums.AlertStatus.Active;
        var (items, total) = await repository.ListFilteredAsync(
            userId,
            status,
            request.Category,
            request.Severity,
            request.UnreadOnly,
            now,
            request.Page,
            request.PageSize,
            cancellationToken);

        return new PagedAlertsDto(
            items.Select(alert => alert.ToDto(now)).ToList(),
            total,
            request.Page,
            request.PageSize);
    }
}