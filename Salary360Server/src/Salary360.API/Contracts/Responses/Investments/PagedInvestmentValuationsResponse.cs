namespace Salary360.API.Contracts.Responses.Investments;

public sealed record PagedInvestmentValuationsResponse(
    IReadOnlyList<InvestmentValuationResponse> Items,
    int Page,
    int PageSize,
    int TotalCount);
