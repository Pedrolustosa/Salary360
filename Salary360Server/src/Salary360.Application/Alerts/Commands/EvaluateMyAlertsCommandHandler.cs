using Microsoft.Extensions.Options;
using Salary360.Application.Alerts.Dtos;
using Salary360.Application.Alerts.Interfaces;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Application.Settings;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Alerts.Commands;

public sealed class EvaluateMyAlertsCommandHandler(
    IAlertEvaluator evaluator,
    IAlertNotifier notifier,
    IAlertPreferenceRepository preferenceRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : ICommandHandler<EvaluateMyAlertsCommand, EvaluateAlertsResultDto>
{
    public async Task<EvaluateAlertsResultDto> HandleAsync(
        EvaluateMyAlertsCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var result = await evaluator.EvaluateAsync(userId, cancellationToken);

        var preference = await preferenceRepository.GetByUserIdAsync(userId, cancellationToken);
        if (preference?.InAppEnabled == true && result.ToNotify.Count > 0)
            await notifier.NotifyAsync(userId, result.ToNotify, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new EvaluateAlertsResultDto(result.Created, result.Updated, result.Resolved);
    }
}