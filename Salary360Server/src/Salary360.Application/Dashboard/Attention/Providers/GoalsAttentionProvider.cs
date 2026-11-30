using Salary360.Application.Allocations.Interfaces;
using Salary360.Application.Common;
using Salary360.Application.Dashboard.Attention;
using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Goals;
using Salary360.Application.Goals.Enums;
using Salary360.Application.Interfaces.Persistence;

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

        var goalIds = goals.Select(goal => goal.Id);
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
                items.Add(new AttentionItemDto(
                    "goal_overdue",
                    AttentionSeverity.Critical,
                    GetOrder(),
                    new Dictionary<string, object> { ["name"] = goal.Name, ["id"] = goal.Id },
                    "goals",
                    null));
                continue;
            }

            if (metrics.Pace == GoalPace.Behind)
            {
                items.Add(new AttentionItemDto(
                    "goal_behind",
                    AttentionSeverity.Warning,
                    GetOrder(),
                    new Dictionary<string, object> { ["name"] = goal.Name, ["id"] = goal.Id },
                    "goals",
                    null));
            }

            if (metrics.PendingThisMonth > 0m)
            {
                items.Add(new AttentionItemDto(
                    "goal_pending_contribution",
                    AttentionSeverity.Info,
                    GetOrder(),
                    new Dictionary<string, object>
                    {
                        ["name"] = goal.Name,
                        ["id"] = goal.Id,
                        ["pending"] = metrics.PendingThisMonth
                    },
                    "goals",
                    null));
            }
        }

        return items;
    }
}