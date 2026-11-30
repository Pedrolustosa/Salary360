namespace Salary360.API.Contracts.Responses.Dashboard;

public sealed record DashboardUpcomingResponse(IReadOnlyList<DashboardUpcomingItemResponse> Items);