namespace Salary360.Application.Investments.Dtos;

public sealed record PagedInvestmentMovementsDto(
    IReadOnlyList<InvestmentMovementDto> Items,
    int Page,
    int PageSize,
    int TotalCount);
