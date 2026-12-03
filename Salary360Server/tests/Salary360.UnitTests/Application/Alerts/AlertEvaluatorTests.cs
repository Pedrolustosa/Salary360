using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;
using Salary360.Application.Alerts.Interfaces;
using Salary360.Application.Alerts.Services;
using Salary360.Application.Common;
using Salary360.Application.Dashboard.Attention;
using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Application.Settings;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Alerts;

public sealed class AlertEvaluatorTests
{
    private static readonly DateTimeOffset FixedNow = new(2026, 11, 20, 12, 0, 0, TimeSpan.Zero);
    private readonly Guid userId = Guid.NewGuid();

    [Fact]
    public async Task EvaluateAsync_CreatesNewAlertsFromAttentionItems()
    {
        var harness = new Harness(FixedNow);
        var item = Item("salary_missing_for_month", "salary_missing_for_month:2026-11", AttentionSeverity.Warning);
        harness.SetAttention(item);

        var result = await harness.Evaluator.EvaluateAsync(userId);

        Assert.Equal(1, result.Created);
        Assert.Single(harness.Alerts);
        Assert.Equal("salary_missing_for_month:2026-11", harness.Alerts[0].ReferenceKey);
    }

    [Fact]
    public async Task EvaluateAsync_KeepsExisting_UpdatesParamsAndSeverity()
    {
        var harness = new Harness(FixedNow);
        var existing = UserAlert.Create(
            userId, "expenses_overdue", AlertCategory.Expenses, AlertSeverity.Warning,
            "expenses_overdue:2026-11", """{"count":1}""", 2026, 11, FixedNow.UtcDateTime);
        harness.Alerts.Add(existing);

        harness.SetAttention(Item(
            "expenses_overdue",
            "expenses_overdue:2026-11",
            AttentionSeverity.Critical,
            new Dictionary<string, object> { ["count"] = 3 }));

        var result = await harness.Evaluator.EvaluateAsync(userId);

        Assert.Equal(0, result.Created);
        Assert.Equal(1, result.Updated);
        Assert.Equal(AlertSeverity.Critical, existing.Severity);
        Assert.Contains("\"count\":3", existing.ParamsJson);
    }

    [Fact]
    public async Task EvaluateAsync_ResolvesStaleAlerts()
    {
        var harness = new Harness(FixedNow);
        var stale = UserAlert.Create(
            userId, "goal_behind", AlertCategory.Goals, AlertSeverity.Warning,
            "goal_behind:old", "{}", 2026, 11, FixedNow.UtcDateTime);
        harness.Alerts.Add(stale);
        harness.SetAttention([]);

        var result = await harness.Evaluator.EvaluateAsync(userId);

        Assert.Equal(1, result.Resolved);
        Assert.NotNull(stale.ResolvedAtUtc);
    }

    [Fact]
    public async Task EvaluateAsync_ReopenWithinCooldown_DoesNotNotify()
    {
        var harness = new Harness(FixedNow);
        var resolvedAt = FixedNow.UtcDateTime.AddHours(-2);
        var existing = UserAlert.Create(
            userId, "allocation_missing", AlertCategory.Allocation, AlertSeverity.Warning,
            "allocation_missing:2026-11", "{}", 2026, 11, resolvedAt.AddDays(-1));
        existing.Resolve(resolvedAt);
        harness.Alerts.Add(existing);

        harness.SetAttention(Item("allocation_missing", "allocation_missing:2026-11", AttentionSeverity.Warning));

        var result = await harness.Evaluator.EvaluateAsync(userId);

        Assert.Empty(result.ToNotify);
        Assert.Null(existing.ResolvedAtUtc);
    }

    [Fact]
    public async Task EvaluateAsync_ReopenAfterCooldown_NotifiesWhenWarningOrHigher()
    {
        var harness = new Harness(FixedNow);
        var resolvedAt = FixedNow.UtcDateTime.AddHours(-30);
        var existing = UserAlert.Create(
            userId, "allocation_missing", AlertCategory.Allocation, AlertSeverity.Warning,
            "allocation_missing:2026-11", "{}", 2026, 11, resolvedAt.AddDays(-2));
        existing.Resolve(resolvedAt);
        harness.Alerts.Add(existing);

        harness.SetAttention(Item("allocation_missing", "allocation_missing:2026-11", AttentionSeverity.Warning));

        var result = await harness.Evaluator.EvaluateAsync(userId);

        Assert.Single(result.ToNotify);
        Assert.Null(existing.ResolvedAtUtc);
    }

    [Fact]
    public async Task EvaluateAsync_DismissedAlert_IsNotRecreatedForSameKey()
    {
        var harness = new Harness(FixedNow);
        var dismissed = UserAlert.Create(
            userId, "expense_due_soon", AlertCategory.Expenses, AlertSeverity.Info,
            "expense_due_soon:abc", "{}", 2026, 11, FixedNow.UtcDateTime);
        dismissed.Dismiss(FixedNow.UtcDateTime);
        harness.Alerts.Add(dismissed);

        harness.SetAttention(Item(
            "expense_due_soon", "expense_due_soon:abc", AttentionSeverity.Info, category: AlertCategory.Expenses));

        var result = await harness.Evaluator.EvaluateAsync(userId);

        Assert.Equal(0, result.Created);
        Assert.Single(harness.Alerts);
        Assert.NotNull(dismissed.DismissedAtUtc);
    }

    [Fact]
    public async Task EvaluateAsync_NewMonthReferenceKey_CreatesSeparateAlert()
    {
        var harness = new Harness(FixedNow);
        var dismissed = UserAlert.Create(
            userId, "salary_missing_for_month", AlertCategory.Salary, AlertSeverity.Warning,
            "salary_missing_for_month:2026-10", "{}", 2026, 10, FixedNow.UtcDateTime);
        dismissed.Dismiss(FixedNow.UtcDateTime);
        harness.Alerts.Add(dismissed);

        harness.SetAttention(Item(
            "salary_missing_for_month", "salary_missing_for_month:2026-11", AttentionSeverity.Warning));

        var result = await harness.Evaluator.EvaluateAsync(userId);

        Assert.Equal(1, result.Created);
        Assert.Equal(2, harness.Alerts.Count);
    }

    [Fact]
    public async Task EvaluateAsync_SeverityIncrease_AddsToNotify()
    {
        var harness = new Harness(FixedNow);
        var existing = UserAlert.Create(
            userId, "expenses_overdue", AlertCategory.Expenses, AlertSeverity.Info,
            "expenses_overdue:2026-11", "{}", 2026, 11, FixedNow.UtcDateTime);
        harness.Alerts.Add(existing);

        harness.SetAttention(Item("expenses_overdue", "expenses_overdue:2026-11", AttentionSeverity.Warning));

        var result = await harness.Evaluator.EvaluateAsync(userId);

        Assert.Single(result.ToNotify);
    }

    [Fact]
    public async Task EvaluateAsync_Idempotent_DoubleRunDoesNotDuplicate()
    {
        var harness = new Harness(FixedNow);
        harness.SetAttention(Item("allocation_deficit", "allocation_deficit:2026-11", AttentionSeverity.Warning));

        await harness.Evaluator.EvaluateAsync(userId);
        var result = await harness.Evaluator.EvaluateAsync(userId);

        Assert.Equal(0, result.Created);
        Assert.Single(harness.Alerts);
    }

    [Fact]
    public async Task EvaluateAsync_DisabledCategory_SkipsCreation()
    {
        var harness = new Harness(FixedNow);
        harness.Preference.Update(
            true, false, AlertSeverity.Warning, AlertCategories.Salary, 3, "pt-BR", FixedNow.UtcDateTime);
        harness.SetAttention(Item(
            "goal_behind", "goal_behind:g1", AttentionSeverity.Warning, category: AlertCategory.Goals));

        var result = await harness.Evaluator.EvaluateAsync(userId);

        Assert.Equal(0, result.Created);
        Assert.Empty(harness.Alerts);
    }

    [Fact]
    public async Task EvaluateAsync_InfoSeverity_DoesNotNotifyOnCreate()
    {
        var harness = new Harness(FixedNow);
        harness.SetAttention(Item(
            "expense_due_soon", "expense_due_soon:x", AttentionSeverity.Info, category: AlertCategory.Expenses));

        var result = await harness.Evaluator.EvaluateAsync(userId);

        Assert.Equal(1, result.Created);
        Assert.Empty(result.ToNotify);
    }

    [Fact]
    public async Task EvaluateAsync_MaxActive_SkipsLowestPriorityCreations()
    {
        var harness = new Harness(FixedNow, maxActive: 1);
        harness.SetAttention(
            Item("expenses_overdue", "expenses_overdue:2026-11", AttentionSeverity.Critical, category: AlertCategory.Expenses),
            Item("allocation_surplus", "allocation_surplus:2026-11", AttentionSeverity.Info, category: AlertCategory.Allocation));

        var result = await harness.Evaluator.EvaluateAsync(userId);

        Assert.Equal(1, result.Created);
        Assert.Single(harness.Alerts);
    }

    [Fact]
    public async Task EvaluateAsync_SnoozedAlert_StaysSnoozedWhenConditionRemains()
    {
        var harness = new Harness(FixedNow);
        var snoozed = UserAlert.Create(
            userId, "expenses_overdue", AlertCategory.Expenses, AlertSeverity.Warning,
            "expenses_overdue:2026-11", "{}", 2026, 11, FixedNow.UtcDateTime);
        snoozed.Snooze(3, FixedNow.UtcDateTime);
        harness.Alerts.Add(snoozed);
        harness.SetAttention(Item("expenses_overdue", "expenses_overdue:2026-11", AttentionSeverity.Warning, category: AlertCategory.Expenses));

        var result = await harness.Evaluator.EvaluateAsync(userId);

        Assert.Equal(0, result.Created);
        Assert.NotNull(snoozed.SnoozedUntilUtc);
        Assert.Empty(result.ToNotify);
    }

    private static AttentionItemDto Item(
        string code,
        string referenceKey,
        AttentionSeverity severity,
        IReadOnlyDictionary<string, object>? parameters = null,
        AlertCategory category = AlertCategory.Salary)
        => new(
            code,
            severity,
            1,
            parameters ?? new Dictionary<string, object>(),
            referenceKey,
            category,
            null,
            null);

    private sealed class Harness
    {
        public List<UserAlert> Alerts { get; } = [];
        public AlertPreference Preference { get; }
        public AlertEvaluator Evaluator { get; }

        private readonly IAttentionProvider provider = Substitute.For<IAttentionProvider>();
        private readonly AttentionOrchestrator orchestrator;

        public Harness(DateTimeOffset now, int maxActive = 100)
        {
            var time = new FixedTimeProvider(now);
            Preference = AlertPreference.CreateDefaults(Guid.Empty, now.UtcDateTime);

            var alertRepository = Substitute.For<IUserAlertRepository>();
            alertRepository.ListByUserAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
                .Returns(_ => Alerts.ToList());
            alertRepository.Add(Arg.Do<UserAlert>(alert => Alerts.Add(alert)));

            var preferenceRepository = Substitute.For<IAlertPreferenceRepository>();
            preferenceRepository.GetByUserIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
                .Returns(_ => Preference);

            var permissionReader = Substitute.For<IUserPermissionReader>();
            foreach (var permission in AppPermissions.All)
                permissionReader.HasPermissionAsync(Arg.Any<Guid>(), permission, Arg.Any<CancellationToken>())
                    .Returns(true);

            provider.GetOrder().Returns(1);
            provider.GetRequiredPermission().Returns(string.Empty);
            provider.GetAsync(Arg.Any<AttentionContext>(), Arg.Any<CancellationToken>())
                .Returns(Array.Empty<AttentionItemDto>());

            orchestrator = new AttentionOrchestrator([provider], NullLogger<AttentionOrchestrator>.Instance);

            var settings = Options.Create(new AlertsSettings
            {
                ReopenCooldownHours = 24,
                MaxActivePerUser = maxActive
            });

            Evaluator = new AlertEvaluator(
                orchestrator,
                alertRepository,
                preferenceRepository,
                permissionReader,
                settings,
                time,
                NullLogger<AlertEvaluator>.Instance);
        }

        public void SetAttention(params AttentionItemDto[] items)
            => provider.GetAsync(Arg.Any<AttentionContext>(), Arg.Any<CancellationToken>())
                .Returns(items);
    }

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}