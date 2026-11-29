using Salary360.Application.Investments.Dtos;

namespace Salary360.API.Contracts.Responses.Investments;

public static class InvestmentResponseMapping
{
    public static InvestmentListItemResponse ToResponse(this InvestmentListItemDto dto)
        => new(
            dto.Id,
            dto.Name,
            dto.Type,
            dto.Class,
            dto.Institution,
            dto.ColorKey,
            dto.IconKey,
            dto.IsArchived,
            dto.NetInvested,
            dto.CurrentValue,
            dto.ValueAsOfYear,
            dto.ValueAsOfMonth,
            dto.IsEstimatedFromCost,
            dto.Result,
            dto.ReturnPercent,
            dto.ShareOfPortfolioPercent,
            dto.PlannedThisMonth,
            dto.ContributedThisMonth,
            dto.PendingThisMonth,
            dto.Notes,
            dto.CreatedAtUtc,
            dto.UpdatedAtUtc);

    public static InvestmentDetailResponse ToResponse(this InvestmentDetailDto dto)
        => new(
            dto.Id,
            dto.Name,
            dto.Type,
            dto.Class,
            dto.Institution,
            dto.ColorKey,
            dto.IconKey,
            dto.IsArchived,
            dto.NetInvested,
            dto.CurrentValue,
            dto.ValueAsOfYear,
            dto.ValueAsOfMonth,
            dto.IsEstimatedFromCost,
            dto.Result,
            dto.ReturnPercent,
            dto.ShareOfPortfolioPercent,
            dto.PlannedThisMonth,
            dto.ContributedThisMonth,
            dto.PendingThisMonth,
            dto.Notes,
            dto.Series.Select(point => new InvestmentSeriesPointResponse(
                point.Year, point.Month, point.CurrentValue, point.NetInvested, point.IsEstimatedFromCost)).ToList(),
            dto.MonthlyReturns.Select(point => new MonthlyReturnPointResponse(
                point.Year, point.Month, point.ReturnPercent)).ToList(),
            dto.CreatedAtUtc,
            dto.UpdatedAtUtc);

    public static InvestmentMovementResponse ToResponse(this InvestmentMovementDto dto)
        => new(dto.Id, dto.Kind, dto.Amount, dto.Year, dto.Month, dto.Note, dto.CreatedAtUtc);

    public static InvestmentValuationResponse ToResponse(this InvestmentValuationDto dto)
        => new(dto.Id, dto.Year, dto.Month, dto.MarketValue, dto.CreatedAtUtc, dto.UpdatedAtUtc);

    public static PagedInvestmentsResponse ToResponse(this PagedInvestmentsDto dto)
        => new(dto.Items.Select(item => item.ToResponse()).ToList(), dto.Page, dto.PageSize, dto.TotalCount);

    public static PagedInvestmentMovementsResponse ToResponse(this PagedInvestmentMovementsDto dto)
        => new(dto.Items.Select(item => item.ToResponse()).ToList(), dto.Page, dto.PageSize, dto.TotalCount);

    public static PagedInvestmentValuationsResponse ToResponse(this PagedInvestmentValuationsDto dto)
        => new(dto.Items.Select(item => item.ToResponse()).ToList(), dto.Page, dto.PageSize, dto.TotalCount);

    public static DeleteInvestmentResponse ToResponse(this DeleteInvestmentResultDto dto)
        => new(dto.Id, dto.UnlinkedAllocationLines);

    public static PortfolioOverviewResponse ToResponse(this PortfolioOverviewDto dto)
        => new(
            dto.InvestmentCount,
            dto.TotalNetInvested,
            dto.TotalCurrentValue,
            dto.TotalResult,
            dto.ReturnPercent,
            dto.IsEstimatedFromCost,
            dto.ByClass.Select(slice => new PortfolioCompositionSliceResponse(
                slice.Key, slice.Value, slice.SharePercent)).ToList(),
            dto.ByType.Select(slice => new PortfolioCompositionSliceResponse(
                slice.Key, slice.Value, slice.SharePercent)).ToList(),
            dto.Holdings.Select(holding => new PortfolioHoldingShareResponse(
                holding.InvestmentId,
                holding.Name,
                holding.Type,
                holding.Class,
                holding.ColorKey,
                holding.IconKey,
                holding.CurrentValue,
                holding.SharePercent)).ToList(),
            dto.ContributedThisMonth,
            dto.PlannedThisMonth,
            dto.RealReturnPercent,
            dto.InflationAvailable,
            dto.Insights.Select(insight => new PortfolioInsightResponse(insight.Code, insight.Params)).ToList());

    public static IReadOnlyList<PortfolioSeriesPointResponse> ToResponse(
        this IReadOnlyList<PortfolioSeriesPointDto> points)
        => points.Select(point => new PortfolioSeriesPointResponse(
            point.Year, point.Month, point.CurrentValue, point.NetInvested, point.IsEstimatedFromCost)).ToList();

    public static InvestmentProjectionResponse ToResponse(this InvestmentProjectionDto dto)
        => new(
            dto.StartValue,
            dto.MonthlyContribution,
            dto.HorizonMonths,
            dto.Scenarios.Select(scenario => new InvestmentProjectionScenarioResponse(
                scenario.Key,
                scenario.AnnualRatePercent,
                scenario.FinalValue,
                scenario.TotalContributed,
                scenario.TotalReturn)).ToList(),
            dto.Series.Select(point => new InvestmentProjectionPointResponse(
                point.Year,
                point.Month,
                point.Conservative,
                point.Base,
                point.Optimistic,
                point.Contributed)).ToList());
}