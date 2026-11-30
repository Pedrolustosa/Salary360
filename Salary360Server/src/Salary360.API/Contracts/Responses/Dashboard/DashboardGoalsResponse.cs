namespace Salary360.API.Contracts.Responses.Dashboard;

public sealed record DashboardGoalsResponse(IReadOnlyList<DashboardGoalItemResponse> Items);