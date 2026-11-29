namespace Salary360.API.Contracts.Responses.Investments;

public sealed record MonthlyReturnPointResponse(
    int Year,
    int Month,
    decimal ReturnPercent);
