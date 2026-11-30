using Salary360.Application.Dashboard.Dtos;

namespace Salary360.Application.Dashboard.Attention;

public interface IAttentionProvider
{
    int GetOrder();

    string GetRequiredPermission();

    Task<IReadOnlyList<AttentionItemDto>> GetAsync(AttentionContext context, CancellationToken cancellationToken = default);
}