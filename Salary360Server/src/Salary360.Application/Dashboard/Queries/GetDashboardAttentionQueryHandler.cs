using Salary360.Application.Dashboard.Attention;
using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Dashboard.Queries;

public sealed class GetDashboardAttentionQueryHandler(
    AttentionOrchestrator orchestrator,
    ICurrentUser currentUser,
    TimeProvider time) : IQueryHandler<GetDashboardAttentionQuery, DashboardAttentionDto>
{
    public async Task<DashboardAttentionDto> HandleAsync(
        GetDashboardAttentionQuery request, CancellationToken cancellationToken = default)
    {
        var context = new AttentionContext
        {
            UserId = currentUser.GetUserId(),
            Year = request.Year,
            Month = request.Month,
            TimeProvider = time
        };

        var items = await orchestrator.CollectAsync(context, cancellationToken);
        return new DashboardAttentionDto(items);
    }
}