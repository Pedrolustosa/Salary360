using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Services;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Financing;

public sealed class RateCalculatorTests
{
    private readonly RateCalculator calculator = new();

    [Fact]
    public void ToMonthlyRate_Monthly_DividesByOneHundred()
    {
        var rate = calculator.ToMonthlyRate(1m, RateKind.Monthly);
        Assert.Equal(0.01m, rate);
    }

    [Fact]
    public void ToMonthlyRate_Annual_ConvertsCompound()
    {
        var rate = calculator.ToMonthlyRate(12.6825030132m, RateKind.Annual);
        Assert.True(Math.Abs(rate - 0.01m) < 0.0000001m);
    }

    [Fact]
    public void Power_IntegerExponent_UsesRepeatedMultiplication()
    {
        Assert.Equal(1.01m * 1.01m * 1.01m, calculator.Power(1.01m, 3));
        Assert.Equal(1m, calculator.Power(1.01m, 0));
    }

    [Fact]
    public void EstimateMonthlyIrr_WithoutCosts_MatchesRate()
    {
        var rateCalculator = calculator;
        var factory = new AmortizationStrategyFactory(rateCalculator);
        var builder = new AmortizationScheduleBuilder(factory);
        var schedule = builder.Build(new(
            100000m,
            12,
            0.01m,
            0m,
            0m,
            AmortizationSystem.Price));

        var cashFlows = schedule.Schedule.Select(row => row.TotalInstallment).ToList();
        var irr = rateCalculator.EstimateMonthlyIrr(100000m, cashFlows);

        Assert.True(Math.Abs(irr - 0.01m) < 0.0001m);
    }
}
