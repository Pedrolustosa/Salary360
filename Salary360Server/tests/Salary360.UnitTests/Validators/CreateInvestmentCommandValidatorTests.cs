using Salary360.Application.Investments.Commands;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Validators;

public sealed class CreateInvestmentCommandValidatorTests
{
    private readonly CreateInvestmentCommandValidator validator = new();

    [Fact]
    public async Task ValidCommand_Passes()
    {
        var result = await validator.ValidateAsync(ValidCommand());
        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task EmptyName_ReturnsRequired()
    {
        var result = await validator.ValidateAsync(ValidCommand() with { Name = "  " });
        Assert.Contains(result.Errors, error => error.ErrorCode == "required");
    }

    [Fact]
    public async Task LongName_ReturnsMaxLength()
    {
        var result = await validator.ValidateAsync(
            ValidCommand() with { Name = new string('n', Investment.MaxNameLength + 1) });
        Assert.Contains(result.Errors, error => error.ErrorCode == "max_length");
    }

    [Fact]
    public async Task InvalidType_ReturnsCode()
    {
        var result = await validator.ValidateAsync(ValidCommand() with { Type = (InvestmentType)999 });
        Assert.Contains(result.Errors, error => error.ErrorCode == "invalid_investment_type");
    }

    [Fact]
    public async Task InvalidColorAndIcon_ReturnCodes()
    {
        var color = await validator.ValidateAsync(ValidCommand() with { ColorKey = (CategoryColor)999 });
        Assert.Contains(color.Errors, error => error.ErrorCode == "invalid_color");

        var icon = await validator.ValidateAsync(ValidCommand() with { IconKey = (CategoryIcon)999 });
        Assert.Contains(icon.Errors, error => error.ErrorCode == "invalid_icon");
    }

    [Fact]
    public async Task LongInstitutionAndNotes_ReturnMaxLength()
    {
        var institution = await validator.ValidateAsync(
            ValidCommand() with { Institution = new string('i', Investment.MaxInstitutionLength + 1) });
        Assert.Contains(institution.Errors, error => error.ErrorCode == "max_length");

        var notes = await validator.ValidateAsync(
            ValidCommand() with { Notes = new string('n', Investment.MaxNotesLength + 1) });
        Assert.Contains(notes.Errors, error => error.ErrorCode == "max_length");
    }

    private static CreateInvestmentCommand ValidCommand()
        => new(
            "CDB",
            InvestmentType.FixedIncome,
            "Bank",
            CategoryColor.Green,
            CategoryIcon.Banknotes,
            null);
}
