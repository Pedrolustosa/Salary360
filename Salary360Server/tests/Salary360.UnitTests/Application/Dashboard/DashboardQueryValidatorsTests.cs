using FluentValidation.TestHelper;
using Salary360.Application.Dashboard.Queries;

namespace Salary360.UnitTests.Application.Dashboard;

public sealed class DashboardQueryValidatorsTests
{
    private static readonly FixedTimeProvider FixedTime = new(new DateTimeOffset(2024, 6, 15, 0, 0, 0, TimeSpan.Zero));
    private readonly GetDashboardSummaryQueryValidator summaryValidator = new(FixedTime);
    private readonly GetDashboardAvailabilityQueryValidator availabilityValidator = new(FixedTime);
    private readonly GetDashboardAttentionQueryValidator attentionValidator = new(FixedTime);
    private readonly GetDashboardCashFlowQueryValidator cashFlowValidator = new(FixedTime);
    private readonly GetDashboardExpensesByCategoryQueryValidator categoryValidator = new(FixedTime);
    private readonly GetDashboardUpcomingQueryValidator upcomingValidator = new();
    private readonly GetDashboardGoalsQueryValidator goalsValidator = new();

    [Fact]
    public void Summary_InvalidMonth_Fails()
    {
        var result = summaryValidator.TestValidate(new GetDashboardSummaryQuery(2024, 13));
        result.ShouldHaveValidationErrorFor(query => query.Month).WithErrorCode("invalid_month");
    }

    [Fact]
    public void Summary_InvalidYear_Fails()
    {
        var result = summaryValidator.TestValidate(new GetDashboardSummaryQuery(1899, 6));
        result.ShouldHaveValidationErrorFor(query => query.Year).WithErrorCode("invalid_year");
    }

    [Fact]
    public void CashFlow_InvalidRange_Fails()
    {
        var result = cashFlowValidator.TestValidate(new GetDashboardCashFlowQuery(2024, 6, 0));
        result.ShouldHaveValidationErrorFor(query => query.Months).WithErrorCode("invalid_range");
    }

    [Fact]
    public void ExpensesByCategory_InvalidLimit_Fails()
    {
        var result = categoryValidator.TestValidate(new GetDashboardExpensesByCategoryQuery(2024, 6, 11));
        result.ShouldHaveValidationErrorFor(query => query.Top).WithErrorCode("invalid_limit");
    }

    [Fact]
    public void Upcoming_InvalidRange_Fails()
    {
        var result = upcomingValidator.TestValidate(new GetDashboardUpcomingQuery(0));
        result.ShouldHaveValidationErrorFor(query => query.Days).WithErrorCode("invalid_range");
    }

    [Fact]
    public void Goals_InvalidLimit_Fails()
    {
        var result = goalsValidator.TestValidate(new GetDashboardGoalsQuery(0));
        result.ShouldHaveValidationErrorFor(query => query.Limit).WithErrorCode("invalid_limit");
    }

    [Fact]
    public void Availability_InvalidMonth_Fails()
    {
        var result = availabilityValidator.TestValidate(new GetDashboardAvailabilityQuery(2024, 0));
        result.ShouldHaveValidationErrorFor(query => query.Month).WithErrorCode("invalid_month");
    }

    [Fact]
    public void Attention_InvalidYear_Fails()
    {
        var result = attentionValidator.TestValidate(new GetDashboardAttentionQuery(3000, 1));
        result.ShouldHaveValidationErrorFor(query => query.Year).WithErrorCode("invalid_year");
    }

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}