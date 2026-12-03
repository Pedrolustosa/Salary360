namespace Salary360.Application.Alerts.Interfaces;

public interface IAlertDigestSender
{
    Task<bool> TrySendDailyDigestAsync(Guid userId, CancellationToken cancellationToken = default);
}