namespace Salary360.Application.Dashboard.Dtos;

public sealed record DashboardCashFlowDto(IReadOnlyList<DashboardCashFlowPointDto> Points);