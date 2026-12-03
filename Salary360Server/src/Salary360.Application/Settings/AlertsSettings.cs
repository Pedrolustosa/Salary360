using System.ComponentModel.DataAnnotations;

namespace Salary360.Application.Settings;

public sealed class AlertsSettings
{
    public const string SectionName = "Alerts";

    public bool Enabled { get; init; } = true;

    [Range(0, 23)]
    public int EvaluationHourUtc { get; init; } = 11;

    [Range(1, 500)]
    public int BatchSize { get; init; } = 50;

    [Range(1, 50)]
    public int MaxNotificationsPerRun { get; init; } = 5;

    [Range(1, 3650)]
    public int RetentionDays { get; init; } = 90;

    [Range(1, 168)]
    public int ReopenCooldownHours { get; init; } = 24;

    [Range(1, 3600)]
    public int EvaluateNowCooldownSeconds { get; init; } = 60;

    [Range(1, 1000)]
    public int MaxActivePerUser { get; init; } = 100;

    [Range(1, 120)]
    public int MaxRunMinutes { get; init; } = 15;
}