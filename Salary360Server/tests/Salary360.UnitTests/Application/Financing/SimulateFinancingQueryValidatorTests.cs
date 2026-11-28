using FluentValidation.TestHelper;
using Microsoft.Extensions.Options;
using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Queries;
using Salary360.Application.Settings;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Financing;

public sealed class SimulateFinancingQueryValidatorTests
{
    private readonly SimulateFinancingQueryValidator validator =
        new(Options.Create(new FinancingSettings()));

    [Fact]
    public void ValidQuery_Passes()
    {
        var result = validator.TestValidate(ValidQuery());
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void DownPaymentExceedsAsset_Fails()
    {
        var result = validator.TestValidate(ValidQuery() with { DownPayment = 200000m });
        result.ShouldHaveValidationErrorFor(x => x.DownPayment)
            .WithErrorCode("down_payment_exceeds_value");
    }

    [Fact]
    public void TermExceedsVehicleLimit_Fails()
    {
        var result = validator.TestValidate(ValidQuery() with
        {
            AssetType = FinancedAssetType.Vehicle,
            TermMonths = 120
        });
        result.ShouldHaveValidationErrorFor(x => x.TermMonths)
            .WithErrorCode("term_exceeds_limit");
    }

    [Fact]
    public void RateOutOfRange_Fails()
    {
        var result = validator.TestValidate(ValidQuery() with { RatePercent = 50m });
        result.ShouldHaveValidationErrorFor(x => x.RatePercent)
            .WithErrorCode("rate_out_of_range");
    }

    [Fact]
    public void TooManyCosts_Fails()
    {
        var costs = Enumerable.Range(1, 21)
            .Select(i => new FinancingCostInputDto($"c{i}", 10m, false, false))
            .ToList();

        var result = validator.TestValidate(ValidQuery() with { Costs = costs });
        result.ShouldHaveValidationErrorFor(x => x.Costs)
            .WithErrorCode("too_many_costs");
    }

    [Fact]
    public void ExtraOutsideTerm_Fails()
    {
        var extras = new[]
        {
            new FinancingExtraPaymentInputDto(100m, ExtraAmortizationEffect.ReduceTerm, OffsetMonths: 20)
        };

        var result = validator.TestValidate(ValidQuery() with { Extras = extras });
        Assert.Contains(result.Errors, error => error.ErrorCode == "extra_outside_term");
    }

    [Fact]
    public void InvalidSystem_Fails()
    {
        var result = validator.TestValidate(ValidQuery() with
        {
            Systems = [(AmortizationSystem)99]
        });
        result.ShouldHaveValidationErrorFor(x => x.Systems)
            .WithErrorCode("invalid_system");
    }

    private static SimulateFinancingQuery ValidQuery()
        => new(
            FinancedAssetType.Property,
            200000m,
            40000m,
            12,
            [AmortizationSystem.Sac, AmortizationSystem.Price],
            RateKind.Monthly,
            1m,
            0m,
            0m,
            [],
            []);
}
