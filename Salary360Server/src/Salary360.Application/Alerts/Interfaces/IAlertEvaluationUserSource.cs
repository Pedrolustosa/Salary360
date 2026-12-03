namespace Salary360.Application.Alerts.Interfaces;

public sealed record AlertEvaluationCandidate(Guid UserId, string Email);

public interface IAlertEvaluationUserSource
{
    Task<IReadOnlyList<AlertEvaluationCandidate>> ListCandidatesAsync(CancellationToken cancellationToken = default);
}