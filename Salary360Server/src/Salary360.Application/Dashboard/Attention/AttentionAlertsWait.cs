using Salary360.Application.Alerts;
using Salary360.Application.Dashboard.Enums;

namespace Salary360.Application.Dashboard.Attention;

public static class AttentionAlertsWait
{
    public static bool ShouldDefer(AttentionContext context, string code)
    {
        if (context.Purpose != AttentionPurpose.Alerts)
            return false;

        var day = context.TimeProvider.GetUtcNow().UtcDateTime.Day;
        return code switch
        {
            "salary_missing_for_month" => day < AlertTimingConstants.MissingSalaryFromDay,
            "allocation_missing" => day < AlertTimingConstants.MissingAllocationFromDay,
            "goal_pending_contribution" => day < AlertTimingConstants.PendingContributionFromDay,
            "no_investment_contribution" => day < AlertTimingConstants.PendingContributionFromDay,
            "investment_valuation_pending" => day < AlertTimingConstants.ValuationPendingFromDay,
            _ => false
        };
    }
}