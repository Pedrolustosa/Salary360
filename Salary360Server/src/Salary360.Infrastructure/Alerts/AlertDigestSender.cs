using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Salary360.Application.Alerts.Interfaces;
using Salary360.Application.Common;
using Salary360.Application.Interfaces.Email;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;
using Salary360.Domain.Interfaces;
using Salary360.Infrastructure.Email;
using Salary360.Infrastructure.Identity;

namespace Salary360.Infrastructure.Alerts;

public sealed class AlertDigestSender(
    IAlertPreferenceRepository preferenceRepository,
    IUserAlertRepository alertRepository,
    UserManager<ApplicationUser> userManager,
    IEmailSender emailSender,
    IEmailTemplateRenderer templateRenderer,
    AlertDigestEmailComposer composer,
    IUnitOfWork unitOfWork,
    IOptions<ProjectSettings> projectOptions,
    IOptions<ClientSettings> clientOptions,
    TimeProvider time,
    ILogger<AlertDigestSender> logger) : IAlertDigestSender
{
    public async Task<bool> TrySendDailyDigestAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var now = time.GetUtcNow().UtcDateTime;
        var today = DateOnly.FromDateTime(now);

        var preference = await preferenceRepository.GetByUserIdAsync(userId, cancellationToken);
        if (preference is null || !preference.EmailEnabled)
            return false;

        if (preference.LastEmailSentAtUtc is not null
            && DateOnly.FromDateTime(preference.LastEmailSentAtUtc.Value) >= today)
            return false;

        var alerts = await alertRepository.ListByUserAsync(userId, cancellationToken);
        var eligible = SelectEligibleAlerts(alerts, today, preference.MinimumEmailSeverity);
        if (eligible.Count == 0)
            return false;

        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user?.Email is null)
        {
            logger.LogWarning("Daily alert digest skipped: user has no e-mail address.");
            return false;
        }

        var baseUrl = clientOptions.Value.BaseUrl.TrimEnd('/');
        var alertsUrl = $"{baseUrl}/alerts";
        var preferencesUrl = $"{baseUrl}/alerts?tab=preferences";
        var counts = eligible
            .GroupBy(alert => alert.Category)
            .ToDictionary(group => group.Key, group => group.Count());

        var content = composer.Compose(
            preference.Language,
            projectOptions.Value.Name,
            alertsUrl,
            preferencesUrl,
            counts);

        var html = templateRenderer.Render(EmailTemplates.AlertDigest, content.TemplateValues);
        await emailSender.SendAsync(user.Email, content.Subject, html, cancellationToken);

        preference.MarkEmailSent(now);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Daily alert digest sent for user {UserId}", userId);
        return true;
    }

    internal static List<UserAlert> SelectEligibleAlerts(
        IReadOnlyList<UserAlert> alerts,
        DateOnly todayUtc,
        AlertSeverity minimumSeverity)
    {
        return alerts
            .Where(alert =>
                alert.ResolvedAtUtc is null
                && alert.DismissedAtUtc is null
                && alert.Severity >= minimumSeverity
                && (
                    (alert.LastNotifiedAtUtc is not null
                     && DateOnly.FromDateTime(alert.LastNotifiedAtUtc.Value) == todayUtc)
                    || (alert.ReadAtUtc is null
                        && DateOnly.FromDateTime(alert.CreatedAtUtc) == todayUtc)))
            .ToList();
    }
}