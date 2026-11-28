using FluentValidation.TestHelper;
using Microsoft.Extensions.Options;
using Salary360.Application.Financing.Commands;
using Salary360.Application.Financing.Dtos;
using Salary360.Application.Settings;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Financing;

public sealed class AddFinancingProposalCommandValidatorTests
{
    private readonly AddFinancingProposalCommandValidator validator = new(
        Options.Create(new FinancingSettings()));

    [Fact]
    public void ValidCommand_Passes()
    {
        var result = validator.TestValidate(Valid());
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void RateOutOfRange_HasCode()
    {
        var result = validator.TestValidate(Valid() with
        {
            RateKind = RateKind.Monthly,
            RatePercent = 50m
        });
        Assert.Contains(result.Errors, error => error.ErrorCode == "rate_out_of_range");
    }

    [Fact]
    public void TooManyCosts_HasCode()
    {
        var costs = Enumerable.Range(1, 21)
            .Select(i => new FinancingCostInputDto($"C{i}", 10m, false, true))
            .ToList();
        var result = validator.TestValidate(Valid() with { Costs = costs });
        result.ShouldHaveValidationErrorFor(x => x.Costs).WithErrorCode("too_many_costs");
    }

    private static AddFinancingProposalCommand Valid()
        => new(
            Guid.NewGuid(),
            "Bank",
            AmortizationSystem.Price,
            RateKind.Monthly,
            1m,
            0m,
            0m,
            null,
            []);
}
