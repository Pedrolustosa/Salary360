namespace Salary360.API.Contracts.Responses.Financing;

public sealed record SyncFinancingExpensesResponse(
    int Created,
    int Updated,
    int Ignored);
