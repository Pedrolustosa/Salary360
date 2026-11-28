using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Services;
using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Financing;

public sealed class SacAmortizationTests
{
    private readonly AmortizationScheduleBuilder builder =
        new(new AmortizationStrategyFactory(new RateCalculator()));

    [Fact]
    public void Sac_ReferenceCase_MatchesKnownFirstInstallmentAndInterest()
    {
        var result = builder.Build(new(
            100000m,
            12,
            0.01m,
            0m,
            0m,
            AmortizationSystem.Sac));

        Assert.Equal(12, result.Schedule.Count);
        Assert.Equal(8333.33m, result.Schedule[0].Amortization);
        Assert.Equal(9333.33m, result.Schedule[0].TotalInstallment);
        Assert.Equal(6500.00m, result.TotalInterest);
        Assert.Equal(0m, result.Schedule[^1].ClosingBalance);
        Assert.Equal(100000m, Money.Round(result.Schedule.Sum(row => row.Amortization + row.ExtraAmount)));
    }

    [Fact]
    public void Sac_Installments_AreDecreasing()
    {
        var result = builder.Build(new(
            100000m,
            12,
            0.01m,
            0m,
            0m,
            AmortizationSystem.Sac));

        for (var i = 1; i < result.Schedule.Count; i++)
            Assert.True(result.Schedule[i].TotalInstallment <= result.Schedule[i - 1].TotalInstallment);
    }
}
