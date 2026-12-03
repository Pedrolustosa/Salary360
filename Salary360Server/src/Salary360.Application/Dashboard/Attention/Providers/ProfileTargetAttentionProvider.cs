using Salary360.Application.Alerts.Interfaces;
using Salary360.Application.Common;
using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Application.Profile;
using Salary360.Application.Profile.Interfaces;
using Salary360.Domain.Enums;

namespace Salary360.Application.Dashboard.Attention.Providers;

public sealed class ProfileTargetAttentionProvider(
    IFinancialProfileRepository profiles,
    IProfileIndicatorCalculator calculator,
    IUserPermissionReader permissionReader) : IAttentionProvider
{
    public int GetOrder() => 90;

    public string GetRequiredPermission() => AppPermissions.FinancialProfile.View;

    public async Task<IReadOnlyList<AttentionItemDto>> GetAsync(
        AttentionContext context, CancellationToken cancellationToken = default)
    {
        var profile = await profiles.GetByUserIdAsync(context.UserId, cancellationToken);
        if (profile is null)
            return [];

        var granted = new HashSet<string>(StringComparer.Ordinal);
        foreach (var permission in new[]
                 {
                     AppPermissions.Goals.View,
                     AppPermissions.Expenses.View,
                     AppPermissions.Salaries.View,
                     AppPermissions.Allocations.View
                 })
        {
            if (await permissionReader.HasPermissionAsync(context.UserId, permission, cancellationToken))
                granted.Add(permission);
        }

        var current = await calculator.CalculateAsync(
            context.UserId, context.Year, context.Month, granted, cancellationToken);
        var items = new List<AttentionItemDto>();

        if (current.EmergencyReserve is { State: IndicatorState.Ready, Status: TargetStatus.Below })
        {
            items.Add(Item(
                "emergency_reserve_below",
                context,
                current.EmergencyReserve.Actual!.Value,
                current.EmergencyReserve.Target!.Value,
                AlertCategory.Goals,
                "goals"));
        }

        var previous = new DateOnly(context.Year, context.Month, 1).AddMonths(-1);
        var prior = await calculator.CalculateAsync(
            context.UserId, previous.Year, previous.Month, granted, cancellationToken);
        if (current.SavingsRate is { State: IndicatorState.Ready, Status: TargetStatus.Below }
            && prior.SavingsRate is { State: IndicatorState.Ready, Status: TargetStatus.Below })
        {
            items.Add(Item(
                "savings_rate_below",
                context,
                current.SavingsRate.Actual!.Value,
                current.SavingsRate.Target!.Value,
                AlertCategory.Allocation,
                "allocations"));
        }

        return items;
    }

    private AttentionItemDto Item(
        string code,
        AttentionContext context,
        decimal actual,
        decimal target,
        AlertCategory category,
        string module)
        => new(
            code,
            AttentionSeverity.Warning,
            GetOrder(),
            new Dictionary<string, object>
            {
                ["year"] = context.Year,
                ["month"] = context.Month,
                ["actual"] = actual,
                ["target"] = target
            },
            $"{code}:{context.Year}-{context.Month:D2}",
            category,
            module,
            null);
}
