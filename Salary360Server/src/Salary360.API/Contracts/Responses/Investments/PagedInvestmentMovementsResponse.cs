namespace Salary360.API.Contracts.Responses.Investments;

public sealed record PagedInvestmentMovementsResponse(
    IReadOnlyList<InvestmentMovementResponse> Items,
    int Page,
    int PageSize,
    int TotalCount);
