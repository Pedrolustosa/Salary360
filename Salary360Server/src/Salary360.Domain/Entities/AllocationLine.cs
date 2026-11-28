using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.Domain.Entities;

public sealed class AllocationLine : Entity
{
    public const int MaxNameLength = 100;
    public const decimal MaxAmount = 999_999_999.99m;

    private AllocationLine()
    {
    }

    internal AllocationLine(
        Guid salaryAllocationId,
        string name,
        AllocationLineType type,
        decimal amount,
        int order,
        Guid? goalId)
    {
        SalaryAllocationId = salaryAllocationId;
        Apply(name, type, amount, order, goalId);
    }

    public Guid SalaryAllocationId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public AllocationLineType Type { get; private set; }

    public decimal Amount { get; private set; }

    public int Order { get; private set; }

    public Guid? GoalId { get; private set; }

    internal void Apply(string name, AllocationLineType type, decimal amount, int order, Guid? goalId)
    {
        Name = name.Trim();
        Type = type;
        Amount = Money.Round(amount);
        Order = order;
        GoalId = goalId;
    }

    internal void ClearGoalLink() => GoalId = null;
}
