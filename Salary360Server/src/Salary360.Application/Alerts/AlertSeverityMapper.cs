using Salary360.Application.Dashboard.Enums;
using Salary360.Domain.Enums;

namespace Salary360.Application.Alerts;

public static class AlertSeverityMapper
{
    public static AlertSeverity FromAttention(AttentionSeverity severity)
        => severity switch
        {
            AttentionSeverity.Critical => AlertSeverity.Critical,
            AttentionSeverity.Warning => AlertSeverity.Warning,
            _ => AlertSeverity.Info
        };
}