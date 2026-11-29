using Salary360.Domain.Common;

namespace Salary360.Domain.Entities;

public sealed class InvestmentValuation : Entity
{
    public const decimal MaxAmount = 999_999_999.99m;

    private InvestmentValuation()
    {
    }

    internal InvestmentValuation(
        Guid investmentId,
        int year,
        int month,
        decimal marketValue,
        DateTime createdAtUtc)
    {
        InvestmentId = investmentId;
        Year = year;
        Month = month;
        CreatedAtUtc = createdAtUtc;
        Apply(marketValue, createdAtUtc);
    }

    public Guid InvestmentId { get; private set; }

    public int Year { get; private set; }

    public int Month { get; private set; }

    public decimal MarketValue { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    internal void Apply(decimal marketValue, DateTime updatedAtUtc)
    {
        if (marketValue < 0 || marketValue > MaxAmount)
            throw new DomainException("Market value must be non-negative.", "must_be_non_negative");

        if (Year is < 1900 or > 2100)
            throw new DomainException("Year is out of range.", "invalid_year");

        if (Month is < 1 or > 12)
            throw new DomainException("Month is out of range.", "invalid_month");

        MarketValue = Money.Round(marketValue);
        UpdatedAtUtc = updatedAtUtc;
    }
}
