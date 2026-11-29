namespace Salary360.API.Contracts.Responses.Investments;

public sealed record InvestmentProjectionPointResponse(
    int Year,
    int Month,
    decimal Conservative,
    decimal Base,
    decimal Optimistic,
    decimal Contributed);
