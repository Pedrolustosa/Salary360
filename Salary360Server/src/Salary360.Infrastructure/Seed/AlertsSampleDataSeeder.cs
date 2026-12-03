using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Salary360.Application.Alerts.Interfaces;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;
using Salary360.Infrastructure.Persistence;
using Salary360.Infrastructure.Seed.Interfaces;

namespace Salary360.Infrastructure.Seed;

public sealed class AlertsSampleDataSeeder(
    AppDbContext dbContext,
    IOptions<SeedSettings> seedOptions,
    IAlertEvaluator evaluator,
    TimeProvider timeProvider,
    ILogger<AlertsSampleDataSeeder> logger) : ISampleDataSeeder
{
    public const string SampleReferenceKeyPrefix = "sample:alert:";

    private static readonly string[] UserProbeKeys =
    [
        $"{SampleReferenceKeyPrefix}read:salary",
        $"{SampleReferenceKeyPrefix}snoozed:allocation",
        $"{SampleReferenceKeyPrefix}dismissed:expenses"
    ];

    private static readonly string[] AdminProbeKeys =
    [
        $"{SampleReferenceKeyPrefix}read:salary",
        $"{SampleReferenceKeyPrefix}dismissed:expenses"
    ];

    public int GetOrder() => 60;

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var settings = seedOptions.Value;
        var now = timeProvider.GetUtcNow().UtcDateTime;

        await SeedUserAsync(settings.User.Email, fullSet: true, now, cancellationToken);
        await SeedUserAsync(settings.Admin.Email, fullSet: false, now, cancellationToken);
    }

    private async Task SeedUserAsync(
        string email, bool fullSet, DateTime now, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(email))
            return;

        var user = await dbContext.Users.AsNoTracking()
            .FirstOrDefaultAsync(candidate => candidate.Email == email, cancellationToken);
        if (user is null)
            return;

        var probeKeys = fullSet ? UserProbeKeys : AdminProbeKeys;
        var alreadySeeded = await dbContext.UserAlerts.AsNoTracking()
            .AnyAsync(
                alert => alert.UserId == user.Id && probeKeys.Contains(alert.ReferenceKey),
                cancellationToken);
        if (alreadySeeded)
        {
            logger.LogInformation("Alerts sample data skipped because the fixed keys already exist.");
            return;
        }

        var (year, month) = CurrentCompetence(now);
        await EnsurePreferencesAsync(user.Id, now, cancellationToken);
        await evaluator.EvaluateAsync(user.Id, cancellationToken);

        var created = fullSet
            ? await AddUserFixedAlertsAsync(user.Id, year, month, now, cancellationToken)
            : await AddAdminFixedAlertsAsync(user.Id, year, month, now, cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Alerts sample data created {Created} fixed-state alerts.", created);
    }

    private async Task EnsurePreferencesAsync(Guid userId, DateTime now, CancellationToken cancellationToken)
    {
        var preference = await dbContext.AlertPreferences
            .FirstOrDefaultAsync(item => item.UserId == userId, cancellationToken);

        if (preference is null)
        {
            preference = AlertPreference.CreateDefaults(userId, now);
            dbContext.AlertPreferences.Add(preference);
            return;
        }

        if (preference.EmailEnabled)
        {
            preference.Update(
                preference.InAppEnabled,
                emailEnabled: false,
                preference.MinimumEmailSeverity,
                preference.EnabledCategories,
                preference.DueReminderLeadDays,
                preference.Language,
                now);
        }
    }

    private async Task<int> AddUserFixedAlertsAsync(
        Guid userId, int year, int month, DateTime now, CancellationToken cancellationToken)
    {
        var created = 0;
        created += await AddIfMissingAsync(userId, BuildSampleAlert(
            userId,
            "salary_missing_for_month",
            AlertCategory.Salary,
            AlertSeverity.Warning,
            $"{SampleReferenceKeyPrefix}read:salary",
            """{"month":"sample"}""",
            year,
            month,
            now,
            alert => alert.MarkRead(now.AddHours(-2))), cancellationToken);

        created += await AddIfMissingAsync(userId, BuildSampleAlert(
            userId,
            "allocation_missing",
            AlertCategory.Allocation,
            AlertSeverity.Warning,
            $"{SampleReferenceKeyPrefix}snoozed:allocation",
            "{}",
            year,
            month,
            now,
            alert => alert.Snooze(7, now)), cancellationToken);

        created += await AddIfMissingAsync(userId, BuildSampleAlert(
            userId,
            "expense_due_soon",
            AlertCategory.Expenses,
            AlertSeverity.Info,
            $"{SampleReferenceKeyPrefix}dismissed:expenses",
            """{"name":"Sample utility","dueDay":10}""",
            year,
            month,
            now,
            alert => alert.Dismiss(now.AddHours(-1))), cancellationToken);

        created += await AddIfMissingAsync(userId, BuildSampleAlert(
            userId,
            "goal_overdue",
            AlertCategory.Goals,
            AlertSeverity.Critical,
            $"{SampleReferenceKeyPrefix}resolved:goals",
            """{"name":"Sample goal"}""",
            year,
            month,
            now,
            alert => alert.Resolve(now.AddDays(-3))), cancellationToken);

        created += await AddIfMissingAsync(userId, BuildSampleAlert(
            userId,
            "installment_this_month",
            AlertCategory.Financing,
            AlertSeverity.Warning,
            $"{SampleReferenceKeyPrefix}active:financing",
            "{}",
            year,
            month,
            now,
            _ => { }), cancellationToken);

        created += await AddIfMissingAsync(userId, BuildSampleAlert(
            userId,
            "investment_valuation_pending",
            AlertCategory.Investments,
            AlertSeverity.Info,
            $"{SampleReferenceKeyPrefix}read:investments",
            """{"name":"Sample fund"}""",
            year,
            month,
            now,
            alert => alert.MarkRead(now.AddMinutes(-30))), cancellationToken);

        return created;
    }

    private async Task<int> AddAdminFixedAlertsAsync(
        Guid userId, int year, int month, DateTime now, CancellationToken cancellationToken)
    {
        var created = 0;
        created += await AddIfMissingAsync(userId, BuildSampleAlert(
            userId,
            "salary_missing_for_month",
            AlertCategory.Salary,
            AlertSeverity.Warning,
            $"{SampleReferenceKeyPrefix}read:salary",
            "{}",
            year,
            month,
            now,
            alert => alert.MarkRead(now)), cancellationToken);

        created += await AddIfMissingAsync(userId, BuildSampleAlert(
            userId,
            "expenses_overdue",
            AlertCategory.Expenses,
            AlertSeverity.Critical,
            $"{SampleReferenceKeyPrefix}dismissed:expenses",
            """{"count":1}""",
            year,
            month,
            now,
            alert => alert.Dismiss(now)), cancellationToken);

        return created;
    }

    private async Task<int> AddIfMissingAsync(
        Guid userId, UserAlert alert, CancellationToken cancellationToken)
    {
        var exists = await dbContext.UserAlerts.AnyAsync(
            item => item.UserId == userId && item.ReferenceKey == alert.ReferenceKey,
            cancellationToken);
        if (exists)
            return 0;

        dbContext.UserAlerts.Add(alert);
        return 1;
    }

    private static UserAlert BuildSampleAlert(
        Guid userId,
        string code,
        AlertCategory category,
        AlertSeverity severity,
        string referenceKey,
        string paramsJson,
        int year,
        int month,
        DateTime now,
        Action<UserAlert> configure)
    {
        var alert = UserAlert.Create(
            userId,
            code,
            category,
            severity,
            referenceKey,
            paramsJson,
            year,
            month,
            now.AddDays(-2));
        configure(alert);
        return alert;
    }

    private static (int Year, int Month) CurrentCompetence(DateTime nowUtc)
        => (nowUtc.Year, nowUtc.Month);
}