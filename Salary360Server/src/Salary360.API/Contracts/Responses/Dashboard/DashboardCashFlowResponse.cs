namespace Salary360.API.Contracts.Responses.Dashboard;

public sealed record DashboardCashFlowResponse(IReadOnlyList<DashboardCashFlowPointResponse> Points);