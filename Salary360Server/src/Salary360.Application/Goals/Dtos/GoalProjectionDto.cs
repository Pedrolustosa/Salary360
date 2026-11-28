namespace Salary360.Application.Goals.Dtos;

public sealed record GoalProjectionDto(
    bool HasProjection,
    decimal? AverageNetContribution,
    int? EstimatedYear,
    int? EstimatedMonth);
