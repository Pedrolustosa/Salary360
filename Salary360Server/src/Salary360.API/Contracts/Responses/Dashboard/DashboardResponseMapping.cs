using Salary360.API.Contracts.Responses.Investments;
using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Dashboard.Enums;

namespace Salary360.API.Contracts.Responses.Dashboard;

public static class DashboardResponseMapping
{
    public static DashboardAvailabilityResponse ToResponse(this DashboardAvailabilityDto dto)
        => new(
            dto.CanViewSalaries,
            dto.CanViewExpenses,
            dto.CanViewAllocations,
            dto.CanViewGoals,
            dto.CanViewFinancing,
            dto.CanViewInvestments,
            dto.HasSalary);

    public static DashboardSummaryResponse ToResponse(this DashboardSummaryDto dto)
        => new(
            dto.Year,
            dto.Month,
            dto.HasSalary,
            dto.NetAmount,
            dto.ExpensesTotal,
            dto.CommittedPercent,
            dto.PlannedSavings,
            dto.FreeAmount,
            dto.AllocationSituation,
            dto.HasAllocation,
            dto.InvestedCurrentValue,
            dto.PortfolioResult,
            dto.OutstandingBalance,
            dto.MonthInstallmentsTotal);

    public static DashboardCashFlowResponse ToResponse(this DashboardCashFlowDto dto)
        => new(dto.Points.Select(point => point.ToResponse()).ToList());

    public static DashboardCashFlowPointResponse ToResponse(this DashboardCashFlowPointDto dto)
        => new(dto.Year, dto.Month, dto.NetAmount, dto.ExpensesTotal, dto.PlannedSavings, dto.FreeAmount);

    public static DashboardExpensesByCategoryResponse ToResponse(this DashboardExpensesByCategoryDto dto)
        => new(dto.Slices.Select(slice => slice.ToResponse()).ToList());

    public static DashboardCategorySliceResponse ToResponse(this DashboardCategorySliceDto dto)
        => new(
            dto.CategoryId,
            dto.Name,
            dto.SystemKey,
            dto.ColorKey,
            dto.IconKey,
            dto.Total,
            dto.PercentOfTotal,
            dto.IsOther);

    public static DashboardGoalsResponse ToResponse(this DashboardGoalsDto dto)
        => new(dto.Items.Select(item => item.ToResponse()).ToList());

    public static DashboardGoalItemResponse ToResponse(this DashboardGoalItemDto dto)
        => new(
            dto.Id,
            dto.Name,
            dto.SavedAmount,
            dto.TargetAmount,
            dto.Progress,
            dto.DeadlineYear,
            dto.DeadlineMonth,
            dto.Pace,
            dto.RequiredPerMonth,
            dto.ColorKey,
            dto.IconKey,
            dto.IsCompleted,
            dto.PlannedThisMonth,
            dto.ContributedThisMonth,
            dto.PendingThisMonth);

    public static DashboardFinancingResponse ToResponse(this DashboardFinancingDto dto)
        => new(
            dto.TotalOutstandingBalance,
            dto.MonthInstallmentsTotal,
            dto.PercentOfNetSalary,
            dto.Plans.Select(plan => plan.ToResponse()).ToList());

    public static DashboardFinancingPlanItemResponse ToResponse(this DashboardFinancingPlanItemDto dto)
        => new(
            dto.PlanId,
            dto.Name,
            dto.OutstandingBalance,
            dto.CurrentMonthInstallment,
            dto.NextInstallmentYear,
            dto.NextInstallmentMonth,
            dto.PercentOfNet);

    public static DashboardInvestmentsResponse ToResponse(this DashboardInvestmentsDto dto)
        => new(
            dto.TotalCurrentValue,
            dto.TotalNetInvested,
            dto.TotalResult,
            dto.ReturnPercent,
            dto.IsEstimatedFromCost,
            dto.ByClass.Select(slice => new PortfolioCompositionSliceResponse(
                slice.Key, slice.Value, slice.SharePercent)).ToList());

    public static DashboardUpcomingResponse ToResponse(this DashboardUpcomingDto dto)
        => new(dto.Items.Select(item => item.ToResponse()).ToList());

    public static DashboardUpcomingItemResponse ToResponse(this DashboardUpcomingItemDto dto)
        => new(
            dto.Kind,
            dto.Name,
            dto.CategoryName,
            dto.DueYear,
            dto.DueMonth,
            dto.DueDay,
            dto.Amount,
            dto.IsOverdue,
            dto.ExpenseId,
            dto.FinancingPlanId);

    public static DashboardAttentionResponse ToResponse(this DashboardAttentionDto dto)
        => new(dto.Items.Select(item => item.ToResponse()).ToList());

    public static AttentionItemResponse ToResponse(this AttentionItemDto dto)
        => new(dto.Code, dto.Severity, dto.Order, dto.Params, dto.ReferenceKey, dto.Category, dto.Module, dto.LinkHint);
}