namespace Salary360.Application.Goals.Dtos;

public sealed record GoalSeriesPointDto(
    int Year,
    int Month,
    decimal SavedAmount,
    decimal ExpectedAmount);
