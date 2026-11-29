namespace Salary360.Application.Investments.Dtos;

public sealed record PagedInvestmentValuationsDto(
    IReadOnlyList<InvestmentValuationDto> Items,
    int Page,
    int PageSize,
    int TotalCount);
