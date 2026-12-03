namespace Salary360.Application.Profile;

public sealed record BudgetSpendSplit(
    decimal Needs,
    decimal Wants,
    IReadOnlyList<Guid> UnclassifiedCategoryIds);
