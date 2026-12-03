using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.Domain.Entities;

public sealed class AlertPreference : AggregateRoot
{
    public const int MaxLanguageLength = 10;

    private AlertPreference()
    {
    }

    public Guid UserId { get; private set; }

    public bool InAppEnabled { get; private set; }

    public bool EmailEnabled { get; private set; }

    public AlertSeverity MinimumEmailSeverity { get; private set; }

    public AlertCategories EnabledCategories { get; private set; }

    public int DueReminderLeadDays { get; private set; }

    public string Language { get; private set; } = "pt-BR";

    public DateTime? LastEmailSentAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public static AlertPreference CreateDefaults(Guid userId, DateTime now)
        => new()
        {
            UserId = userId,
            InAppEnabled = true,
            EmailEnabled = false,
            MinimumEmailSeverity = AlertSeverity.Warning,
            EnabledCategories = AlertCategories.All,
            DueReminderLeadDays = 3,
            Language = "pt-BR",
            UpdatedAtUtc = now
        };

    public void Update(
        bool inAppEnabled,
        bool emailEnabled,
        AlertSeverity minimumEmailSeverity,
        AlertCategories enabledCategories,
        int dueReminderLeadDays,
        string language,
        DateTime now)
    {
        InAppEnabled = inAppEnabled;
        EmailEnabled = emailEnabled;
        MinimumEmailSeverity = minimumEmailSeverity;
        EnabledCategories = enabledCategories;
        DueReminderLeadDays = dueReminderLeadDays;
        Language = string.IsNullOrWhiteSpace(language) ? "pt-BR" : language.Trim();
        UpdatedAtUtc = now;
    }

    public void MarkEmailSent(DateTime now)
    {
        LastEmailSentAtUtc = now;
        UpdatedAtUtc = now;
    }
}