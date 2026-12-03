using Salary360.Application.Expenses.Dtos;
using Salary360.Application.Profile;
using Salary360.Application.Profile.Dtos;
using Salary360.Application.Profile.Services;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Profile;

public sealed class ProfileIndicatorTests
{
    private readonly TargetStatusEvaluator evaluator = new();
    private readonly BudgetModelAdherenceIndicator adherence;
    private readonly SavingsRateIndicator savings;
    private readonly EmergencyReserveIndicator reserve;

    public ProfileIndicatorTests()
    {
        adherence = new BudgetModelAdherenceIndicator(evaluator);
        savings = new SavingsRateIndicator(evaluator);
        reserve = new EmergencyReserveIndicator(evaluator);
    }

    [Fact]
    public void Adherence_ReferenceSplit_IsWithinTarget()
    {
        var piece = (AdherenceIndicatorPiece)adherence.Evaluate(Context(5000m, 2500m, 1500m, 1000m));
        Assert.Equal(IndicatorState.Ready, piece.Value.State);
        Assert.All(piece.Value.Groups, group => Assert.Equal(TargetStatus.WithinTarget, group.Status));
        Assert.Equal(50m, piece.Value.Groups.Single(group => group.Group == BudgetGroup.Needs).ActualPercent);
        Assert.Equal(30m, piece.Value.Groups.Single(group => group.Group == BudgetGroup.Wants).ActualPercent);
        Assert.Equal(20m, piece.Value.Groups.Single(group => group.Group == BudgetGroup.Future).ActualPercent);
    }

    [Fact]
    public void Adherence_ShiftedFutureAndWants_AreUnderAndOver()
    {
        var piece = (AdherenceIndicatorPiece)adherence.Evaluate(Context(5000m, 2500m, 2000m, 500m));
        var future = piece.Value.Groups.Single(group => group.Group == BudgetGroup.Future);
        var wants = piece.Value.Groups.Single(group => group.Group == BudgetGroup.Wants);
        Assert.Equal(10m, future.ActualPercent);
        Assert.Equal(-10m, future.DifferencePoints);
        Assert.Equal(TargetStatus.Under, future.Status);
        Assert.Equal(40m, wants.ActualPercent);
        Assert.Equal(10m, wants.DifferencePoints);
        Assert.Equal(TargetStatus.Over, wants.Status);
    }

    [Theory]
    [InlineData(1.99, TargetStatus.WithinTarget)]
    [InlineData(2, TargetStatus.WithinTarget)]
    [InlineData(2.01, TargetStatus.Over)]
    [InlineData(-2.01, TargetStatus.Under)]
    public void Tolerance_Boundaries(decimal difference, TargetStatus status)
    {
        Assert.Equal(status, evaluator.ComparePoints(difference));
    }

    [Fact]
    public void Savings_OnTarget_WhenRateMatches()
    {
        var piece = (LevelIndicatorPiece)savings.Evaluate(Context(5000m, 0m, 0m, 1000m));
        Assert.Equal(20m, piece.Value.Actual);
        Assert.Equal(TargetStatus.OnTarget, piece.Value.Status);
    }

    [Fact]
    public void Savings_WithoutAllocation_IsInsufficient()
    {
        var piece = (LevelIndicatorPiece)savings.Evaluate(Context(5000m, 0m, 0m, 0m, hasAllocation: false));
        Assert.Equal(IndicatorState.InsufficientData, piece.Value.State);
    }

    [Fact]
    public void Reserve_OnTarget_AndBelow()
    {
        var onTarget = Context(5000m, 0m, 0m, 0m, hasGoal: true, saved: 18000m, average: 3000m);
        var hit = (LevelIndicatorPiece)reserve.Evaluate(onTarget);
        Assert.Equal(6.0m, hit.Value.Actual);
        Assert.Equal(TargetStatus.OnTarget, hit.Value.Status);

        var below = (LevelIndicatorPiece)reserve.Evaluate(
            Context(5000m, 0m, 0m, 0m, hasGoal: true, saved: 9000m, average: 3000m));
        Assert.Equal(3.0m, below.Value.Actual);
        Assert.Equal(TargetStatus.Below, below.Value.Status);
    }

    [Fact]
    public void Reserve_ZeroAverage_DoesNotDivide()
    {
        var piece = (LevelIndicatorPiece)reserve.Evaluate(
            Context(5000m, 0m, 0m, 0m, hasGoal: true, saved: 1000m, average: 0m));
        Assert.Equal(IndicatorState.InsufficientData, piece.Value.State);
    }

    [Fact]
    public void Resolver_SkipsUnclassifiedAndZeroTotals()
    {
        var needs = Guid.NewGuid();
        var wants = Guid.NewGuid();
        var open = Guid.NewGuid();
        var zero = Guid.NewGuid();
        var split = new BudgetGroupResolver().Split(
            [
                Category(needs, 2500m),
                Category(wants, 1500m),
                Category(open, 80m),
                Category(zero, 0m)
            ],
            new Dictionary<Guid, BudgetGroup>
            {
                [needs] = BudgetGroup.Needs,
                [wants] = BudgetGroup.Wants
            });

        Assert.Equal(2500m, split.Needs);
        Assert.Equal(1500m, split.Wants);
        Assert.Equal([open], split.UnclassifiedCategoryIds);
    }

    [Fact]
    public void EffectivePayday_ClampsShortMonths()
    {
        Assert.Equal(28, FinancialProfile.EffectivePayday(31, 2026, 2));
        Assert.Equal(31, FinancialProfile.EffectivePayday(31, 2026, 1));
    }

    private static ProfileIndicatorContext Context(
        decimal net,
        decimal needs,
        decimal wants,
        decimal future,
        bool hasAllocation = true,
        bool hasGoal = false,
        decimal saved = 0m,
        decimal? average = null)
        => new()
        {
            EmergencyReserveMonths = 6,
            TargetSavingsRatePercent = 20m,
            NeedsPercent = 50m,
            WantsPercent = 30m,
            FuturePercent = 20m,
            NetAmount = net,
            HasAllocation = hasAllocation,
            HasExpenses = true,
            NeedsSpent = needs,
            WantsSpent = wants,
            PlannedReserve = future,
            PlannedInvestment = 0m,
            HasEmergencyGoal = hasGoal,
            SavedEmergency = saved,
            AverageMonthlyExpenses = average
        };

    private static ExpenseCategorySummaryDto Category(Guid id, decimal total)
        => new(id, "Name", null, CategoryColor.Slate, CategoryIcon.Home, total, 0m);
}
