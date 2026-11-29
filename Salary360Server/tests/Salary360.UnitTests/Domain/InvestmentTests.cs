using Salary360.Domain.Common;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Domain;

public sealed class InvestmentTests
{
    [Fact]
    public void Withdrawal_WithoutValuation_AboveNet_ThrowsInsufficientBalance()
    {
        var investment = Create();
        investment.AddMovement(MovementKind.Contribution, 100m, 2024, 1, null, DateTime.UtcNow);

        var exception = Assert.Throws<DomainException>(() =>
            investment.AddMovement(MovementKind.Withdrawal, 150m, 2024, 2, null, DateTime.UtcNow));

        Assert.Equal("insufficient_balance", exception.Code);
    }

    [Fact]
    public void Withdrawal_WithValuation_AboveMarketValue_ThrowsInsufficientBalance()
    {
        var investment = Create();
        investment.AddMovement(MovementKind.Contribution, 100m, 2024, 1, null, DateTime.UtcNow);
        investment.SetValuation(2024, 1, 80m, DateTime.UtcNow);

        var exception = Assert.Throws<DomainException>(() =>
            investment.AddMovement(MovementKind.Withdrawal, 90m, 2024, 1, null, DateTime.UtcNow));

        Assert.Equal("insufficient_balance", exception.Code);
    }

    [Fact]
    public void Archived_BlocksMovementsAndValuations()
    {
        var investment = Create();
        investment.AddMovement(MovementKind.Contribution, 100m, 2024, 1, null, DateTime.UtcNow);
        investment.SetArchived(true, DateTime.UtcNow);

        var movement = Assert.Throws<DomainException>(() =>
            investment.AddMovement(MovementKind.Contribution, 10m, 2024, 2, null, DateTime.UtcNow));
        Assert.Equal("investment_archived", movement.Code);

        var valuation = Assert.Throws<DomainException>(() =>
            investment.SetValuation(2024, 2, 120m, DateTime.UtcNow));
        Assert.Equal("investment_archived", valuation.Code);
    }

    [Fact]
    public void SetValuation_SameCompetence_ReplacesValue()
    {
        var investment = Create();
        investment.AddMovement(MovementKind.Contribution, 100m, 2024, 1, null, DateTime.UtcNow);
        var first = investment.SetValuation(2024, 1, 110m, DateTime.UtcNow);
        var second = investment.SetValuation(2024, 1, 125m, DateTime.UtcNow);

        Assert.Equal(first.Id, second.Id);
        Assert.Equal(125m, investment.LatestValuation()!.MarketValue);
        Assert.Single(investment.Valuations);
    }

    [Fact]
    public void Withdrawal_WithValuation_SumOfSameMonthExceedsMarket_ThrowsInsufficientBalance()
    {
        var investment = Create();
        investment.AddMovement(MovementKind.Contribution, 1000m, 2024, 1, null, DateTime.UtcNow);
        investment.SetValuation(2024, 1, 1100m, DateTime.UtcNow);
        investment.AddMovement(MovementKind.Withdrawal, 600m, 2024, 1, null, DateTime.UtcNow);

        var exception = Assert.Throws<DomainException>(() =>
            investment.AddMovement(MovementKind.Withdrawal, 600m, 2024, 1, null, DateTime.UtcNow));

        Assert.Equal("insufficient_balance", exception.Code);
    }

    [Fact]
    public void SetValuation_LowerThanExistingWithdrawals_ThrowsInsufficientBalance()
    {
        var investment = Create();
        investment.AddMovement(MovementKind.Contribution, 1000m, 2024, 1, null, DateTime.UtcNow);
        investment.SetValuation(2024, 1, 1100m, DateTime.UtcNow);
        investment.AddMovement(MovementKind.Withdrawal, 900m, 2024, 1, null, DateTime.UtcNow);

        var exception = Assert.Throws<DomainException>(() =>
            investment.SetValuation(2024, 1, 800m, DateTime.UtcNow));

        Assert.Equal("insufficient_balance", exception.Code);
        Assert.Equal(1100m, investment.LatestValuation()!.MarketValue);
    }

    [Fact]
    public void SetValuation_InsertThatInvalidatesWithdrawals_ThrowsInsufficientBalance()
    {
        var investment = Create();
        investment.AddMovement(MovementKind.Contribution, 100m, 2024, 1, null, DateTime.UtcNow);
        investment.AddMovement(MovementKind.Withdrawal, 80m, 2024, 3, null, DateTime.UtcNow);

        var exception = Assert.Throws<DomainException>(() =>
            investment.SetValuation(2024, 2, 50m, DateTime.UtcNow));

        Assert.Equal("insufficient_balance", exception.Code);
        Assert.Empty(investment.Valuations);
    }

    private static Investment Create()
        => new(
            Guid.NewGuid(),
            "Test",
            InvestmentType.FixedIncome,
            null,
            CategoryColor.Green,
            CategoryIcon.Banknotes,
            null,
            DateTime.UtcNow);
}
