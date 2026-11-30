using Salary360.Application.Investments;
using Salary360.Application.Investments.Queries;

namespace Salary360.UnitTests.Validators;

public sealed class GetInvestmentProjectionQueryValidatorTests
{
    private readonly GetInvestmentProjectionQueryValidator validator = new();

    [Fact]
    public async Task ValidQuery_Passes()
    {
        var result = await validator.ValidateAsync(ValidQuery());
        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task RateOutOfRange_ReturnsInvalidRate()
    {
        var low = await validator.ValidateAsync(
            ValidQuery() with { AnnualRatePercent = InvestmentLimits.MinAnnualRatePercent - 1m });
        Assert.Contains(low.Errors, error => error.ErrorCode == "invalid_rate");

        var high = await validator.ValidateAsync(
            ValidQuery() with { AnnualRatePercent = InvestmentLimits.MaxAnnualRatePercent + 1m });
        Assert.Contains(high.Errors, error => error.ErrorCode == "invalid_rate");
    }

    [Fact]
    public async Task HorizonOutOfRange_ReturnsInvalidHorizon()
    {
        var zero = await validator.ValidateAsync(ValidQuery() with { HorizonMonths = 0 });
        Assert.Contains(zero.Errors, error => error.ErrorCode == "invalid_horizon");

        var tooLong = await validator.ValidateAsync(
            ValidQuery() with { HorizonMonths = InvestmentLimits.MaxHorizonMonths + 1 });
        Assert.Contains(tooLong.Errors, error => error.ErrorCode == "invalid_horizon");
    }

    [Fact]
    public async Task NegativeMonthlyContribution_ReturnsMustBeNonNegative()
    {
        var result = await validator.ValidateAsync(ValidQuery() with { MonthlyContribution = -1m });
        Assert.Contains(result.Errors, error => error.ErrorCode == "must_be_non_negative");
    }

    private static GetInvestmentProjectionQuery ValidQuery()
        => new(null, 100m, 8m, 12);
}
