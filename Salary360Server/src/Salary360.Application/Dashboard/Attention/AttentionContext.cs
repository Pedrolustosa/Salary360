using Salary360.Application.Dashboard.Enums;

namespace Salary360.Application.Dashboard.Attention;

public sealed class AttentionContext
{
    public required Guid UserId { get; init; }

    public required int Year { get; init; }

    public required int Month { get; init; }

    public required TimeProvider TimeProvider { get; init; }

    public AttentionPurpose Purpose { get; init; } = AttentionPurpose.Dashboard;

    public int? DueReminderLeadDays { get; init; }
}