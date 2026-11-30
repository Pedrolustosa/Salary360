using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Expenses.Interfaces;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Domain.Common;

namespace Salary360.Application.Dashboard.Queries;

public sealed class GetDashboardExpensesByCategoryQueryHandler(
    IExpenseMonthTotalsReader expenseReader,
    ICurrentUser currentUser) : IQueryHandler<GetDashboardExpensesByCategoryQuery, DashboardExpensesByCategoryDto>
{
    public async Task<DashboardExpensesByCategoryDto> HandleAsync(
        GetDashboardExpensesByCategoryQuery request, CancellationToken cancellationToken = default)
    {
        var summary = await expenseReader.GetMonthSummaryAsync(
            currentUser.GetUserId(), request.Year, request.Month, cancellationToken);

        var ordered = summary.ByCategory.OrderByDescending(category => category.Total).ToList();
        var top = ordered.Take(request.Top).Select(category => new DashboardCategorySliceDto(
            category.CategoryId,
            category.Name,
            category.SystemKey,
            category.ColorKey,
            category.IconKey,
            category.Total,
            category.PercentOfTotal,
            false)).ToList();

        var rest = ordered.Skip(request.Top).ToList();
        if (rest.Count > 0)
        {
            var otherTotal = Money.Round(rest.Sum(category => category.Total));
            var percent = summary.Total == 0m
                ? 0m
                : Money.Round(otherTotal / summary.Total * 100m);
            top.Add(new DashboardCategorySliceDto(
                null,
                "other",
                "other",
                null,
                null,
                otherTotal,
                percent,
                true));
        }

        return new DashboardExpensesByCategoryDto(top);
    }
}