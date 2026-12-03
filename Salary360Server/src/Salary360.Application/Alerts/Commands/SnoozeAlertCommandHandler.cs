using Salary360.Application.Alerts;
using Salary360.Application.Alerts.Dtos;
using Salary360.Application.Common.Exceptions;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Alerts.Commands;

public sealed class SnoozeAlertCommandHandler(
    IUserAlertRepository repository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time) : ICommandHandler<SnoozeAlertCommand, AlertDto>
{
    public async Task<AlertDto> HandleAsync(
        SnoozeAlertCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var alert = await repository.GetByIdForUserAsync(request.AlertId, userId, cancellationToken)
                    ?? throw new NotFoundException("Alert", request.AlertId, "alert_not_found");

        var now = time.GetUtcNow().UtcDateTime;
        alert.Snooze(request.Days, now);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return alert.ToDto(now);
    }
}