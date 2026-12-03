namespace Salary360.Application.Alerts.Interfaces;

public interface IUserPermissionReader
{
    Task<bool> HasPermissionAsync(Guid userId, string permission, CancellationToken cancellationToken = default);
}