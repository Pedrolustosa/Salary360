using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.Domain.Entities;

public sealed class CategoryBudgetGroup : Entity
{
    private CategoryBudgetGroup()
    {
    }

    public CategoryBudgetGroup(Guid userId, Guid categoryId, BudgetGroup group)
    {
        if (group is not (BudgetGroup.Needs or BudgetGroup.Wants))
            throw new DomainException("A category group must be needs or wants.", "out_of_range");

        UserId = userId;
        CategoryId = categoryId;
        Group = group;
    }

    public Guid UserId { get; private set; }

    public Guid CategoryId { get; private set; }

    public BudgetGroup Group { get; private set; }
}
