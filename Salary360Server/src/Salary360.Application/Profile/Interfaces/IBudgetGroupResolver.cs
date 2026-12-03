using Salary360.Application.Expenses.Dtos;
using Salary360.Domain.Enums;

namespace Salary360.Application.Profile.Interfaces;

public interface IBudgetGroupResolver
{
    BudgetSpendSplit Split(
        IReadOnlyList<ExpenseCategorySummaryDto> byCategory,
        IReadOnlyDictionary<Guid, BudgetGroup> groups);
}
