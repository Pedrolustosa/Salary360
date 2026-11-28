using Salary360.Application.Goals.Commands;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Validators;

public sealed class CreateGoalCommandValidatorTests
{
    private readonly CreateGoalCommandValidator validator = new(
        new FixedTimeProvider(new DateTimeOffset(2024, 6, 15, 0, 0, 0, TimeSpan.Zero)));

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
    public async Task DeadlineInPast_ReturnsCode()
    {
        var result = await validator.ValidateAsync(
            ValidCommand() with { DeadlineYear = 2024, DeadlineMonth = 5 });
        Assert.Contains(result.Errors, error => error.ErrorCode == "deadline_in_past");
    }

    [Fact]
    public async Task DeadlineTooFar_ReturnsCode()
    {
        var result = await validator.ValidateAsync(
            ValidCommand() with { DeadlineYear = 2080, DeadlineMonth = 1 });
        Assert.Contains(result.Errors, error => error.ErrorCode == "deadline_too_far");
    }

    private static CreateGoalCommand ValidCommand()
        => new(
            "Emergency",
            GoalType.EmergencyFund,
            1000m,
            100m,
            2025,
            6,
            CategoryColor.Green,
            CategoryIcon.Banknotes,
            null);

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}
