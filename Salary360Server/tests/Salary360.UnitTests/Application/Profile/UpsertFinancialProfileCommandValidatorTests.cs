using Salary360.Application.Profile.Commands;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Profile;

public sealed class UpsertFinancialProfileCommandValidatorTests
{
    private readonly UpsertFinancialProfileCommandValidator validator = new();

    [Fact]
    public void Custom_RejectsPercentsThatDoNotSumTo100()
    {
        var result = validator.Validate(Command(AllocationModel.Custom, 40m, 30m, 20m));
        Assert.Contains(result.Errors, error => error.ErrorCode == "percents_must_sum_100");
    }

    [Fact]
    public void FiftyThirtyTwenty_IgnoresPercentRange()
    {
        var result = validator.Validate(Command(AllocationModel.FiftyThirtyTwenty, null, null, null));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void RejectsDashboardWindowAndDuplicateCategory()
    {
        var categoryId = Guid.NewGuid();
        var command = Command(AllocationModel.FiftyThirtyTwenty, null, null, null) with
        {
            DefaultDashboardMonths = 9,
            CategoryGroups =
            [
                new CategoryBudgetGroupInput(categoryId, BudgetGroup.Needs),
                new CategoryBudgetGroupInput(categoryId, BudgetGroup.Wants)
            ]
        };
        var result = validator.Validate(command);
        Assert.Contains(result.Errors, error => error.ErrorCode == "invalid_dashboard_months");
        Assert.Contains(result.Errors, error => error.ErrorCode == "duplicate_category");
    }

    [Fact]
    public void RejectsNotesOver500()
    {
        var command = Command(AllocationModel.FiftyThirtyTwenty, null, null, null) with
        {
            Notes = new string('a', 501)
        };
        var result = validator.Validate(command);
        Assert.Contains(result.Errors, error => error.ErrorCode == "notes_too_long");
    }

    private static UpsertFinancialProfileCommand Command(
        AllocationModel model,
        decimal? needs,
        decimal? wants,
        decimal? future)
        => new(
            6,
            20m,
            model,
            needs,
            wants,
            future,
            5,
            12,
            null,
            false,
            6,
            null,
            null,
            []);
}
