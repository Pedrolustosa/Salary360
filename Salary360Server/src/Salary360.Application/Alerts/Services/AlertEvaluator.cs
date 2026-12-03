using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Salary360.Application.Alerts.Interfaces;
using Salary360.Application.Common;
using Salary360.Application.Dashboard.Attention;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Application.Settings;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.Application.Alerts.Services;

public sealed class AlertEvaluator(
    AttentionOrchestrator orchestrator,
    IUserAlertRepository alertRepository,
    IAlertPreferenceRepository preferenceRepository,
    IUserPermissionReader permissionReader,
    IOptions<AlertsSettings> settings,
    TimeProvider time,
    ILogger<AlertEvaluator> logger) : IAlertEvaluator
{
    public async Task<AlertEvaluationResult> EvaluateAsync(
        Guid userId, CancellationToken cancellationToken = default)
    {
        var now = time.GetUtcNow().UtcDateTime;
        var (year, month) = Competence.Current(time);

        var preference = await preferenceRepository.GetByUserIdAsync(userId, cancellationToken);
        if (preference is null)
        {
            preference = AlertPreference.CreateDefaults(userId, now);
            preferenceRepository.Add(preference);
        }

        var granted = new HashSet<string>(StringComparer.Ordinal);
        foreach (var permission in AppPermissions.All)
        {
            if (await permissionReader.HasPermissionAsync(userId, permission, cancellationToken))
                granted.Add(permission);
        }

        var gate = new DelegateAttentionPermissionGate(permission =>
            string.IsNullOrEmpty(permission) || granted.Contains(permission));

        var context = new AttentionContext
        {
            UserId = userId,
            Year = year,
            Month = month,
            TimeProvider = time,
            Purpose = AttentionPurpose.Alerts,
            DueReminderLeadDays = preference.DueReminderLeadDays
        };

        var attentionItems = await orchestrator.CollectAllAsync(context, gate, cancellationToken);
        attentionItems = attentionItems
            .Where(item => preference.EnabledCategories.IsCategoryEnabled(item.Category))
            .ToList();

        var alerts = await alertRepository.ListByUserAsync(userId, cancellationToken);
        var byReference = alerts.ToDictionary(alert => alert.ReferenceKey);
        var currentKeys = attentionItems.Select(item => item.ReferenceKey).ToHashSet(StringComparer.Ordinal);

        var created = 0;
        var updated = 0;
        var resolved = 0;
        var toNotify = new List<UserAlert>();
        var activeCount = alerts.Count(alert =>
            alert.ResolvedAtUtc is null && alert.DismissedAtUtc is null);
        var maxActive = settings.Value.MaxActivePerUser;
        var reopenCooldown = TimeSpan.FromHours(settings.Value.ReopenCooldownHours);

        foreach (var item in attentionItems)
        {
            var severity = AlertSeverityMapper.FromAttention(item.Severity);
            var paramsJson = AlertParamsJson.Serialize(item.Params);

            if (byReference.TryGetValue(item.ReferenceKey, out var existing))
            {
                if (existing.DismissedAtUtc is not null)
                    continue;

                if (existing.ResolvedAtUtc is not null)
                {
                    var resolvedAt = existing.ResolvedAtUtc.Value;
                    existing.Reopen(now);
                    var increased = existing.UpdateCondition(paramsJson, severity, now);
                    updated++;
                    if (now - resolvedAt >= reopenCooldown && existing.Severity >= AlertSeverity.Warning)
                        toNotify.Add(existing);
                    continue;
                }

                var severityIncreased = existing.UpdateCondition(paramsJson, severity, now);
                updated++;
                if (IsNotifiable(existing.Severity, severityIncreased))
                    toNotify.Add(existing);
                continue;
            }

            if (activeCount >= maxActive)
            {
                logger.LogWarning("User alert cap reached during evaluation.");
                continue;
            }

            var createdAlert = UserAlert.Create(
                userId,
                item.Code,
                item.Category,
                severity,
                item.ReferenceKey,
                paramsJson,
                year,
                month,
                now);
            alertRepository.Add(createdAlert);
            byReference[item.ReferenceKey] = createdAlert;
            activeCount++;
            created++;
            if (severity >= AlertSeverity.Warning)
                toNotify.Add(createdAlert);
        }

        foreach (var alert in alerts.Where(alert => alert.DismissedAtUtc is null && alert.ResolvedAtUtc is null))
        {
            if (!currentKeys.Contains(alert.ReferenceKey))
            {
                alert.Resolve(now);
                resolved++;
            }
        }

        return new AlertEvaluationResult(created, updated, resolved, toNotify);
    }

    private static bool IsNotifiable(AlertSeverity severity, bool severityIncreased)
        => severity >= AlertSeverity.Warning && severityIncreased;
}