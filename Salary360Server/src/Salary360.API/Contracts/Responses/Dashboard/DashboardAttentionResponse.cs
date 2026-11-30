namespace Salary360.API.Contracts.Responses.Dashboard;

public sealed record DashboardAttentionResponse(IReadOnlyList<AttentionItemResponse> Items);