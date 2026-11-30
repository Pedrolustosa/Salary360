namespace Salary360.Application.Dashboard.Dtos;

public sealed record DashboardUpcomingDto(IReadOnlyList<DashboardUpcomingItemDto> Items);