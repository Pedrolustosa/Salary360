namespace Salary360.Domain.Enums;

[Flags]
public enum AlertCategories
{
    None = 0,
    Salary = 1 << 0,
    Allocation = 1 << 1,
    Expenses = 1 << 2,
    Goals = 1 << 3,
    Financing = 1 << 4,
    Investments = 1 << 5,
    All = Salary | Allocation | Expenses | Goals | Financing | Investments
}