using Salary360.Application.Expenses.Dtos;
using Salary360.Application.Profile.Interfaces;
using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.Application.Profile.Services;

public sealed class BudgetGroupResolver : IBudgetGroupResolver
{
    public BudgetSpendSplit Split(
        IReadOnlyList<ExpenseCategorySummaryDto> byCategory,
        IReadOnlyDictionary<Guid, BudgetGroup> groups)
    {
        decimal needs = 0m;
        decimal wants = 0m;
        var unclassified = new List<Guid>();

        foreach (var category in byCategory)
        {
            if (category.Total == 0m)
                continue;

            if (!groups.TryGetValue(category.CategoryId, out var group))
            {
                unclassified.Add(category.CategoryId);
                continue;
            }

            if (group == BudgetGroup.Needs)
                needs += category.Total;
            else if (group == BudgetGroup.Wants)
                wants += category.Total;
        }

        return new BudgetSpendSplit(Money.Round(needs), Money.Round(wants), unclassified);
    }
}
