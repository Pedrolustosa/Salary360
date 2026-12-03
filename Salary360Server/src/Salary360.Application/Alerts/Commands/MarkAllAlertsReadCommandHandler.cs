using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Alerts.Commands;

public sealed class MarkAllAlertsReadCommandHandler(
    IUserAlertRepository repository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time) : ICommandHandler<MarkAllAlertsReadCommand, int>
{
    public async Task<int> HandleAsync(
        MarkAllAlertsReadCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var now = time.GetUtcNow().UtcDateTime;
        await repository.MarkAllReadAsync(userId, now, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return 0;
    }
}