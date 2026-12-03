namespace Salary360.Application.Alerts.Interfaces;

public interface IAlertEvaluator
{
    Task<AlertEvaluationResult> EvaluateAsync(Guid userId, CancellationToken cancellationToken = default);
}