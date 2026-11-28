namespace Salary360.API.Contracts.Responses.Goals;

public sealed record GoalSeriesPointResponse(
    int Year,
    int Month,
    decimal SavedAmount,
    decimal ExpectedAmount);
