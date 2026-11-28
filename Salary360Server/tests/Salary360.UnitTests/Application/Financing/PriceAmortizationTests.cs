using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Services;
using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Financing;

public sealed class PriceAmortizationTests
{
    private readonly AmortizationScheduleBuilder builder =
        new(new AmortizationStrategyFactory(new RateCalculator()));

    [Fact]
    public void Price_ReferenceCase_MatchesKnownInstallmentAndInterest()
    {
        var result = builder.Build(new(
            100000m,
            12,
            0.01m,
            0m,
            0m,
            AmortizationSystem.Price));

        Assert.Equal(12, result.Schedule.Count);
        Assert.Equal(8884.88m, result.Schedule[0].TotalInstallment);
        Assert.True(result.TotalInterest >= 6618.50m && result.TotalInterest <= 6618.60m);
        Assert.Equal(0m, result.Schedule[^1].ClosingBalance);
        Assert.Equal(100000m, Money.Round(result.Schedule.Sum(row => row.Amortization + row.ExtraAmount)));
    }

    [Fact]
    public void Price_BaseInstallment_IsConstant()
    {
        var result = builder.Build(new(
            100000m,
            12,
            0.01m,
            0m,
            0m,
            AmortizationSystem.Price));

        var bases = result.Schedule
            .Select(row => Money.Round(row.Amortization + row.Interest))
            .ToList();

        Assert.All(bases.Take(bases.Count - 1), value => Assert.Equal(bases[0], value));
    }

    [Fact]
    public void Price_ZeroRate_EqualsPrincipalOverTerm()
    {
        var result = builder.Build(new(
            120000m,
            12,
            0m,
            0m,
            0m,
            AmortizationSystem.Price));

        Assert.Equal(10000m, result.Schedule[0].TotalInstallment);
        Assert.Equal(0m, result.TotalInterest);
        Assert.Equal(0m, result.Schedule[^1].ClosingBalance);
    }
}
