using Salary360.Application.Alerts;
using Salary360.Application.Alerts.Dtos;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Entities;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Alerts.Commands;

public sealed class SaveAlertPreferencesCommandHandler(
    IAlertPreferenceRepository repository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time) : ICommandHandler<SaveAlertPreferencesCommand, AlertPreferencesDto>
{
    public async Task<AlertPreferencesDto> HandleAsync(
        SaveAlertPreferencesCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var now = time.GetUtcNow().UtcDateTime;
        var preference = await repository.GetByUserIdAsync(userId, cancellationToken);
        if (preference is null)
        {
            preference = AlertPreference.CreateDefaults(userId, now);
            repository.Add(preference);
        }

        preference.Update(
            request.InAppEnabled,
            request.EmailEnabled,
            request.MinimumEmailSeverity,
            request.EnabledCategories,
            request.DueReminderLeadDays,
            request.Language,
            now);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return preference.ToDto();
    }
}