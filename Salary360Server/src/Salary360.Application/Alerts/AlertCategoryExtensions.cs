using Salary360.Domain.Enums;

namespace Salary360.Application.Alerts;

public static class AlertCategoryExtensions
{
    public static AlertCategories ToFlag(this AlertCategory category)
        => category switch
        {
            AlertCategory.Salary => AlertCategories.Salary,
            AlertCategory.Allocation => AlertCategories.Allocation,
            AlertCategory.Expenses => AlertCategories.Expenses,
            AlertCategory.Goals => AlertCategories.Goals,
            AlertCategory.Financing => AlertCategories.Financing,
            AlertCategory.Investments => AlertCategories.Investments,
            _ => AlertCategories.None
        };

    public static bool IsCategoryEnabled(this AlertCategories enabled, AlertCategory category)
        => (enabled & category.ToFlag()) != 0;
}