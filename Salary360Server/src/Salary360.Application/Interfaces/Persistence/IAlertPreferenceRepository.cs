using Salary360.Domain.Entities;

namespace Salary360.Application.Interfaces.Persistence;

public interface IAlertPreferenceRepository
{
    Task<AlertPreference?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    void Add(AlertPreference preference);
}