using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Salary360.Application.Alerts.Interfaces;
using Salary360.Domain.Enums;
using Salary360.Infrastructure.Identity;

namespace Salary360.Infrastructure.Alerts;

public sealed class AlertEvaluationUserSource(UserManager<ApplicationUser> userManager) : IAlertEvaluationUserSource
{
    public async Task<IReadOnlyList<AlertEvaluationCandidate>> ListCandidatesAsync(
        CancellationToken cancellationToken = default)
    {
        var users = await userManager.Users
            .AsNoTracking()
            .Where(user => user.Status == UserStatus.Active && user.EmailConfirmed)
            .Select(user => new AlertEvaluationCandidate(user.Id, user.Email!))
            .ToListAsync(cancellationToken);

        return users;
    }
}