using Microsoft.Extensions.Logging;
using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Interfaces.Identity;

namespace Salary360.Application.Dashboard.Attention;

public sealed class AttentionOrchestrator(
    IEnumerable<IAttentionProvider> providers,
    ICurrentUserPermissions permissions,
    ILogger<AttentionOrchestrator> logger)
{
    public async Task<IReadOnlyList<AttentionItemDto>> CollectAsync(
        AttentionContext context, CancellationToken cancellationToken = default)
    {
        var items = new List<AttentionItemDto>();

        foreach (var provider in providers.OrderBy(provider => provider.GetOrder()))
        {
            var required = provider.GetRequiredPermission();
            if (required.Length > 0 && !permissions.HasPermission(required))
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

        return items
            .OrderByDescending(item => item.Severity)
            .ThenBy(item => item.Order)
            .Take(8)
            .ToList();
    }

    public static AttentionSeverity MapSeverity(bool critical) =>
        critical ? AttentionSeverity.Critical : AttentionSeverity.Warning;
}