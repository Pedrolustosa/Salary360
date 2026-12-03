namespace Salary360.Application.Alerts.Dtos;

public sealed record PagedAlertsDto(
    IReadOnlyList<AlertDto> Items,
    int Total,
    int Page,
    int PageSize);