namespace Salary360.API.Contracts.Responses.Alerts;

public sealed record PagedAlertsResponse(
    IReadOnlyList<AlertResponse> Items,
    int Total,
    int Page,
    int PageSize);