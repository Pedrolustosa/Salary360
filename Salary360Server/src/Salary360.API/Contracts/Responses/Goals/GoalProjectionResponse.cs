namespace Salary360.API.Contracts.Responses.Goals;

public sealed record GoalProjectionResponse(
    bool HasProjection,
    decimal? AverageNetContribution,
    int? EstimatedYear,
    int? EstimatedMonth);
