using Salary360.Application.Alerts;
using Salary360.Application.Alerts.Dtos;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Entities;

namespace Salary360.Application.Alerts.Queries;

public sealed class GetAlertPreferencesQueryHandler(
    IAlertPreferenceRepository repository,
    ICurrentUser currentUser,
    TimeProvider time) : IQueryHandler<GetAlertPreferencesQuery, AlertPreferencesDto>
{
    public async Task<AlertPreferencesDto> HandleAsync(
        GetAlertPreferencesQuery request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var preference = await repository.GetByUserIdAsync(userId, cancellationToken);
        if (preference is null)
            return AlertPreference.CreateDefaults(userId, time.GetUtcNow().UtcDateTime).ToDto();

        return preference.ToDto();
    }
}