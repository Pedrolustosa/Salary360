namespace Salary360.API.Contracts.Responses.Dashboard;

public sealed record DashboardExpensesByCategoryResponse(IReadOnlyList<DashboardCategorySliceResponse> Slices);