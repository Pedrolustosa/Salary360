using Microsoft.Extensions.Logging;
using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Dashboard.Enums;

namespace Salary360.Application.Dashboard.Attention;

public sealed class AttentionOrchestrator(
    IEnumerable<IAttentionProvider> providers,
    ILogger<AttentionOrchestrator> logger)
{
    public Task<IReadOnlyList<AttentionItemDto>> CollectAsync(
        AttentionContext context,
        IAttentionPermissionGate permissionGate,
        CancellationToken cancellationToken = default)
        => CollectInternalAsync(context, permissionGate, 8, cancellationToken);

    public Task<IReadOnlyList<AttentionItemDto>> CollectAllAsync(
        AttentionContext context,
        IAttentionPermissionGate permissionGate,
        CancellationToken cancellationToken = default)
        => CollectInternalAsync(context, permissionGate, null, cancellationToken);

    private async Task<IReadOnlyList<AttentionItemDto>> CollectInternalAsync(
        AttentionContext context,
        IAttentionPermissionGate permissionGate,
        int? maxItems,
        CancellationToken cancellationToken)
    {
        var items = new List<AttentionItemDto>();

        foreach (var provider in providers.OrderBy(provider => provider.GetOrder()))
        {
            var required = provider.GetRequiredPermission();
            if (required.Length > 0 && !permissionGate.Has(required))
                continue;

            try
            {
                items.AddRange(await provider.GetAsync(context, cancellationToken));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Attention provider {Provider} failed.", provider.GetType().Name);
            }
        }

        var ordered = items
            .OrderByDescending(item => item.Severity)
            .ThenBy(item => item.Order);

        return maxItems is null
            ? ordered.ToList()
            : ordered.Take(maxItems.Value).ToList();
    }

    public static AttentionSeverity MapSeverity(bool critical) =>
        critical ? AttentionSeverity.Critical : AttentionSeverity.Warning;
}