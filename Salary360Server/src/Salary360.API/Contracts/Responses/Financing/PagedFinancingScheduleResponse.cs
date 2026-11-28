namespace Salary360.API.Contracts.Responses.Financing;

public sealed record PagedFinancingScheduleResponse(
    IReadOnlyList<AmortizationScheduleRowResponse> Items,
    int Total,
    int Page,
    int PageSize,
    decimal? InterestSaved);
