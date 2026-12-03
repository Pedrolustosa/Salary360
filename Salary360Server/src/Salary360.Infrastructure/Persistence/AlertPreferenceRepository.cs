using Microsoft.EntityFrameworkCore;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Entities;

namespace Salary360.Infrastructure.Persistence;

public sealed class AlertPreferenceRepository(AppDbContext context) : IAlertPreferenceRepository
{
    public Task<AlertPreference?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        => context.AlertPreferences.FirstOrDefaultAsync(preference => preference.UserId == userId, cancellationToken);

    public void Add(AlertPreference preference) => context.AlertPreferences.Add(preference);
}