using Salary360.Application.Common;
using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Financing.Interfaces;
using Salary360.Application.Goals;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Entities;

namespace Salary360.Application.Dashboard.Queries;

public sealed class GetDashboardUpcomingQueryHandler(
    IExpenseRepository expenseRepository,
    IContractedFinancingSnapshotReader financingReader,
    ICurrentUser currentUser,
    ICurrentUserPermissions permissions,
    TimeProvider time) : IQueryHandler<GetDashboardUpcomingQuery, DashboardUpcomingDto>
{
    public async Task<DashboardUpcomingDto> HandleAsync(
        GetDashboardUpcomingQuery request, CancellationToken cancellationToken = default)
    {
        var (year, month) = GoalCompetence.Current(time);
        var today = time.GetUtcNow().UtcDateTime.Day;
        var userId = currentUser.GetUserId();
        var items = new List<DashboardUpcomingItemDto>();

        var (expenses, _) = await expenseRepository.ListAsync(
            userId, year, month, null, null, false, 1, Expense.MaxPerUserPerMonth, cancellationToken);

        foreach (var expense in expenses)
        {
            var dueDay = Expense.ResolveDueDay(expense.Year, expense.Month, expense.DueDay);
            var isOverdue = dueDay > 0 && today > dueDay;
            var dueSoon = dueDay > 0 && !isOverdue && dueDay >= today && dueDay <= today + request.Days;
            if (!isOverdue && !dueSoon)
                continue;

            items.Add(new DashboardUpcomingItemDto(
                UpcomingItemKind.Expense,
                expense.Name,
                expense.CategoryName,
                expense.Year,
                expense.Month,
                dueDay == 0 ? null : dueDay,
                expense.Amount,
                isOverdue,
                expense.Id,
                null));
        }

        if (permissions.HasPermission(AppPermissions.Financing.View))
        {
            var financing = await financingReader.GetAsync(userId, year, month, cancellationToken);
            foreach (var plan in financing.Plans)
            {
                if (plan.CurrentMonthInstallment is not > 0m)
                    continue;

                items.Add(new DashboardUpcomingItemDto(
                    UpcomingItemKind.FinancingInstallment,
                    plan.Name,
                    null,
                    year,
                    month,
                    null,
                    plan.CurrentMonthInstallment.Value,
                    false,
                    null,
                    plan.PlanId));
            }
        }

        var ordered = items
            .OrderByDescending(item => item.IsOverdue)
            .ThenBy(item => item.DueDay is null or 0 ? int.MaxValue : item.DueDay)
            .ThenBy(item => item.Name)
            .Take(10)
            .ToList();

        return new DashboardUpcomingDto(ordered);
    }
}