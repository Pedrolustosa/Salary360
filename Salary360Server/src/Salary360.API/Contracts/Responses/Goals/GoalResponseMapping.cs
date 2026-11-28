using Salary360.Application.Goals.Dtos;

namespace Salary360.API.Contracts.Responses.Goals;

public static class GoalResponseMapping
{
    public static GoalListItemResponse ToResponse(this GoalListItemDto dto)
        => new(
            dto.Id,
            dto.Name,
            dto.Type,
            dto.TargetAmount,
            dto.InitialAmount,
            dto.SavedAmount,
            dto.Progress,
            dto.RemainingAmount,
            dto.StartYear,
            dto.StartMonth,
            dto.DeadlineYear,
            dto.DeadlineMonth,
            dto.MonthsRemaining,
            dto.RequiredPerMonth,
            dto.Pace,
            dto.ColorKey,
            dto.IconKey,
            dto.IsArchived,
            dto.IsCompleted,
            dto.PlannedThisMonth,
            dto.ContributedThisMonth,
            dto.PendingThisMonth);

    public static GoalDetailResponse ToResponse(this GoalDetailDto dto)
        => new(
            dto.Id,
            dto.Name,
            dto.Type,
            dto.TargetAmount,
            dto.InitialAmount,
            dto.SavedAmount,
            dto.Progress,
            dto.RemainingAmount,
            dto.StartYear,
            dto.StartMonth,
            dto.DeadlineYear,
            dto.DeadlineMonth,
            dto.MonthsRemaining,
            dto.RequiredPerMonth,
            dto.Pace,
            dto.ColorKey,
            dto.IconKey,
            dto.Notes,
            dto.IsArchived,
            dto.IsCompleted,
            dto.PlannedThisMonth,
            dto.ContributedThisMonth,
            dto.PendingThisMonth,
            new GoalProjectionResponse(
                dto.Projection.HasProjection,
                dto.Projection.AverageNetContribution,
                dto.Projection.EstimatedYear,
                dto.Projection.EstimatedMonth),
            dto.Series.Select(point => new GoalSeriesPointResponse(
                point.Year, point.Month, point.SavedAmount, point.ExpectedAmount)).ToList(),
            dto.CreatedAtUtc,
            dto.UpdatedAtUtc);

    public static GoalContributionResponse ToResponse(this GoalContributionDto dto)
        => new(dto.Id, dto.Kind, dto.Amount, dto.Year, dto.Month, dto.Note, dto.CreatedAtUtc);

    public static PagedGoalsResponse ToResponse(this PagedGoalsDto dto)
        => new(dto.Items.Select(item => item.ToResponse()).ToList(), dto.Page, dto.PageSize, dto.TotalCount);

    public static PagedGoalContributionsResponse ToResponse(this PagedGoalContributionsDto dto)
        => new(dto.Items.Select(item => item.ToResponse()).ToList(), dto.Page, dto.PageSize, dto.TotalCount);

    public static GoalsOverviewResponse ToResponse(this GoalsOverviewDto dto)
        => new(
            dto.TotalTarget,
            dto.TotalSaved,
            dto.OverallProgress,
            dto.RequiredMonthlyTotal,
            dto.PlannedThisMonthTotal,
            dto.PaceCounts,
            dto.NetAmount,
            dto.RequiredPercentOfNet);

    public static DeleteGoalResponse ToResponse(this DeleteGoalResultDto dto)
        => new(dto.Id, dto.UnlinkedAllocationLines);
}
