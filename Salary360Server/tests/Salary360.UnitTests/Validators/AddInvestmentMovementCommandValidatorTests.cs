using Salary360.Application.Investments.Commands;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Validators;

public sealed class AddInvestmentMovementCommandValidatorTests
{
    private static readonly DateTimeOffset FixedUtc = new(2026, 11, 15, 12, 0, 0, TimeSpan.Zero);
    private readonly AddInvestmentMovementCommandValidator validator = new(new FixedTimeProvider(FixedUtc));

    [Fact]
    public async Task ValidCommand_Passes()
    {
        var result = await validator.ValidateAsync(ValidCommand());
        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task NonPositiveAmount_ReturnsMustBePositive()
    {
        var result = await validator.ValidateAsync(ValidCommand() with { Amount = 0m });
        Assert.Contains(result.Errors, error => error.ErrorCode == "must_be_positive");
    }

    [Fact]
    public async Task FutureCompetence_ReturnsCode()
    {
        var result = await validator.ValidateAsync(ValidCommand() with { Year = 2027, Month = 1 });
        Assert.Contains(result.Errors, error => error.ErrorCode == "future_competence");
    }

    [Fact]
    public async Task InvalidKind_ReturnsCode()
    {
        var result = await validator.ValidateAsync(ValidCommand() with { Kind = (MovementKind)999 });
        Assert.Contains(result.Errors, error => error.ErrorCode == "invalid_kind");
    }

    [Fact]
    public async Task LongNote_ReturnsMaxLength()
    {
        var result = await validator.ValidateAsync(
            ValidCommand() with { Note = new string('n', InvestmentMovement.MaxNoteLength + 1) });
        Assert.Contains(result.Errors, error => error.ErrorCode == "max_length");
    }

    private static AddInvestmentMovementCommand ValidCommand()
        => new(
            Guid.NewGuid(),
            MovementKind.Contribution,
            100m,
            FixedUtc.Year,
            FixedUtc.Month,
            null);

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}
