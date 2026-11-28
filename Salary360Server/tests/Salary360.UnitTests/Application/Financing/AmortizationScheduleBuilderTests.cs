using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Services;
using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Financing;

public sealed class AmortizationScheduleBuilderTests
{
    private readonly AmortizationScheduleBuilder builder =
        new(new AmortizationStrategyFactory(new RateCalculator()));

    [Fact]
    public void ReduceTerm_EndsEarly_AndSavesInterest()
    {
        var extras = new[]
        {
            new FinancingExtraPaymentInputDto(20000m, ExtraAmortizationEffect.ReduceTerm, OffsetMonths: 1)
        };

        var withExtra = builder.Build(new(
            100000m,
            12,
            0.01m,
            0m,
            0m,
            AmortizationSystem.Price,
            extras));

        Assert.True(withExtra.Schedule.Count < 12);
        Assert.NotNull(withExtra.BaselineSchedule);
        Assert.Equal(12, withExtra.BaselineSchedule!.Count);
        Assert.True(withExtra.InterestSaved > 0m);
        Assert.Equal(0m, withExtra.Schedule[^1].ClosingBalance);
    }

    [Fact]
    public void ReduceInstallment_KeepsTerm_AndLowersLaterInstallments()
    {
        var extras = new[]
        {
            new FinancingExtraPaymentInputDto(20000m, ExtraAmortizationEffect.ReduceInstallment, OffsetMonths: 1)
        };

        var withExtra = builder.Build(new(
            100000m,
            12,
            0.01m,
            0m,
            0m,
            AmortizationSystem.Price,
            extras));

        Assert.Equal(12, withExtra.Schedule.Count);
        Assert.True(withExtra.Schedule[1].TotalInstallment < withExtra.BaselineSchedule![1].TotalInstallment);
        Assert.True(withExtra.InterestSaved > 0m);
    }

    [Fact]
    public void ExtraExceedingBalance_IsRejected()
    {
        var extras = new[]
        {
            new FinancingExtraPaymentInputDto(200000m, ExtraAmortizationEffect.ReduceTerm, OffsetMonths: 1)
        };

        var exception = Assert.Throws<DomainException>(() => builder.Build(new(
            100000m,
            12,
            0.01m,
            0m,
            0m,
            AmortizationSystem.Price,
            extras)));

        Assert.Equal("extra_exceeds_balance", exception.Code);
    }

    [Fact]
    public void Schedule_Invariants_HoldForBothSystems()
    {
        foreach (var system in new[] { AmortizationSystem.Sac, AmortizationSystem.Price })
        {
            var result = builder.Build(new(100000m, 24, 0.012m, 0m, 0m, system));
            Assert.Equal(24, result.Schedule.Count);
            Assert.Equal(0m, result.Schedule[^1].ClosingBalance);
            Assert.Equal(100000m, Money.Round(result.Schedule.Sum(row => row.Amortization + row.ExtraAmount)));
        }
    }
}
