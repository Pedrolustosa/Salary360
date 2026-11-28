using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.Domain.Entities;

public sealed class FinancingExtraPayment : Entity
{
    public const decimal MaxAmount = 999_999_999.99m;

    private FinancingExtraPayment()
    {
    }

    internal FinancingExtraPayment(
        Guid planId,
        int year,
        int month,
        decimal amount,
        ExtraAmortizationEffect effect,
        DateTime createdAtUtc)
    {
        PlanId = planId;
        CreatedAtUtc = createdAtUtc;
        Apply(year, month, amount, effect);
    }

    public Guid PlanId { get; private set; }

    public int Year { get; private set; }

    public int Month { get; private set; }

    public decimal Amount { get; private set; }

    public ExtraAmortizationEffect Effect { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private void Apply(int year, int month, decimal amount, ExtraAmortizationEffect effect)
    {
        if (year is < 1900 or > 2100)
            throw new DomainException("Year is out of range.", "invalid_year");

        if (month is < 1 or > 12)
            throw new DomainException("Month is out of range.", "invalid_month");

        if (amount <= 0 || amount > MaxAmount)
            throw new DomainException("Amount must be positive.", "must_be_positive");

        if (!Enum.IsDefined(effect))
            throw new DomainException("Invalid extra amortization effect.", "invalid_extra_effect");

        Year = year;
        Month = month;
        Amount = Money.Round(amount);
        Effect = effect;
    }
}
