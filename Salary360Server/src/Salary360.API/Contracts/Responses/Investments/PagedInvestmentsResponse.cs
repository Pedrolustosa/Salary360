namespace Salary360.API.Contracts.Responses.Investments;

public sealed record PagedInvestmentsResponse(
    IReadOnlyList<InvestmentListItemResponse> Items,
    int Page,
    int PageSize,
    int TotalCount);
