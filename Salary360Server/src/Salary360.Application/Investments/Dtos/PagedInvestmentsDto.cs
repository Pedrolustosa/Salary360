namespace Salary360.Application.Investments.Dtos;

public sealed record PagedInvestmentsDto(
    IReadOnlyList<InvestmentListItemDto> Items,
    int Page,
    int PageSize,
    int TotalCount);
