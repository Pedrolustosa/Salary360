using Salary360.Application.Allocations.Interfaces;
using Salary360.Application.Common;
using Salary360.Application.Dashboard.Attention;
using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Goals;
using Salary360.Application.Goals.Enums;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Enums;

namespace Salary360.Application.Dashboard.Attention.Providers;

public sealed class GoalsAttentionProvider(
    IGoalRepository goalRepository,
    IAllocationCompetenceReader allocationReader,
    GoalMetricsBuilder metricsBuilder) : IAttentionProvider
{
    public int GetOrder() => 40;

    public string GetRequiredPermission() => AppPermissions.Goals.View;

    public async Task<IReadOnlyList<AttentionItemDto>> GetAsync(
        AttentionContext context, CancellationToken cancellationToken = default)
    {
        var goals = await goalRepository.ListActiveForOverviewAsync(context.UserId, cancellationToken);
        if (goals.Count == 0)
            return [];

        var planned = await allocationReader.GetByCompetenceAsync(
            context.UserId, context.Year, context.Month, cancellationToken);
        var plannedByGoal = planned is null
            ? new Dictionary<Guid, decimal>()
            : planned.Lines
                .Where(line => line.GoalId.HasValue)
                .GroupBy(line => line.GoalId!.Value)
                .ToDictionary(group => group.Key, group => group.Sum(line => line.Amount));

        var items = new List<AttentionItemDto>();
        foreach (var goal in goals)
        {
            var metrics = metricsBuilder.ToListItem(
                goal,
                context.Year,
                context.Month,
                plannedByGoal.GetValueOrDefault(goal.Id));

            if (metrics.Pace == GoalPace.Overdue)
            {
                const string code = "goal_overdue";
                items.Add(new AttentionItemDto(
                    code,
                    AttentionSeverity.Critical,
                    GetOrder(),
                    new Dictionary<string, object> { ["name"] = goal.Name, ["id"] = goal.Id },
                    $"{code}:{goal.Id}",
                    AlertCategory.Goals,
                    "goals",
                    null));
                continue;
            }

            if (metrics.Pace == GoalPace.Behind)
            {
                const string code = "goal_behind";
                items.Add(new AttentionItemDto(
                    code,
                    AttentionSeverity.Warning,
                    GetOrder(),
                    new Dictionary<string, object> { ["name"] = goal.Name, ["id"] = goal.Id },
                    $"{code}:{goal.Id}",
                    AlertCategory.Goals,
                    "goals",
                    null));
            }

            if (metrics.PendingThisMonth > 0m)
            {
                const string code = "goal_pending_contribution";
                if (AttentionAlertsWait.ShouldDefer(context, code))
                    continue;

                items.Add(new AttentionItemDto(
                    code,
                    AttentionSeverity.Info,
                    GetOrder(),
                    new Dictionary<string, object>
                    {
                        ["name"] = goal.Name,
                        ["id"] = goal.Id,
                        ["pending"] = metrics.PendingThisMonth
                    },
                    $"{code}:{goal.Id}:{context.Year}-{context.Month:D2}",
                    AlertCategory.Goals,
                    "goals",
                    null));
            }
        }

        return items;
    }
}