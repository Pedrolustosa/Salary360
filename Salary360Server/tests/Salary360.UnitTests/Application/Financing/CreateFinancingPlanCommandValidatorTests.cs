using FluentValidation.TestHelper;
using Microsoft.Extensions.Options;
using Salary360.Application.Financing.Commands;
using Salary360.Application.Settings;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Financing;

public sealed class CreateFinancingPlanCommandValidatorTests
{
    private readonly CreateFinancingPlanCommandValidator validator = new(
        Options.Create(new FinancingSettings()));

    [Fact]
    public void ValidCommand_Passes()
    {
        var result = validator.TestValidate(Valid());
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void EmptyName_HasRequired()
    {
        var result = validator.TestValidate(Valid() with { Name = "" });
        result.ShouldHaveValidationErrorFor(x => x.Name).WithErrorCode("required");
    }

    [Fact]
    public void DownPaymentExceeds_HasCode()
    {
        var result = validator.TestValidate(Valid() with { AssetValue = 100m, DownPayment = 100m });
        Assert.Contains(result.Errors, error => error.ErrorCode == "down_payment_exceeds_value");
    }

    [Fact]
    public void TermExceedsVehicleLimit_HasCode()
    {
        var result = validator.TestValidate(Valid() with
        {
            AssetType = FinancedAssetType.Vehicle,
            TermMonths = 120
        });
        Assert.Contains(result.Errors, error => error.ErrorCode == "term_exceeds_limit");
    }

    private static CreateFinancingPlanCommand Valid()
        => new("Plan", FinancedAssetType.Property, 100000m, 20000m, 240, null, null);
}
