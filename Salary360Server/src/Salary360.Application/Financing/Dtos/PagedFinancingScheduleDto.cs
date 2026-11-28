namespace Salary360.Application.Financing.Dtos;

public sealed record PagedFinancingScheduleDto(
    IReadOnlyList<AmortizationScheduleRowDto> Items,
    int Total,
    int Page,
    int PageSize,
    decimal? InterestSaved);
