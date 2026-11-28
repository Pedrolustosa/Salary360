using Salary360.Domain.Common;

namespace Salary360.Domain.Entities;

public sealed class FinancingCost : Entity
{
    public const int MaxNameLength = 100;
    public const decimal MaxAmount = 999_999_999.99m;

    private FinancingCost()
    {
    }

    internal FinancingCost(Guid proposalId, string name, decimal amount, bool financed, bool countsTowardCet)
    {
        ProposalId = proposalId;
        Apply(name, amount, financed, countsTowardCet);
    }

    public Guid ProposalId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public decimal Amount { get; private set; }

    public bool Financed { get; private set; }

    public bool CountsTowardCet { get; private set; }

    internal void Apply(string name, decimal amount, bool financed, bool countsTowardCet)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Cost name is required.", "required");

        var trimmed = name.Trim();
        if (trimmed.Length > MaxNameLength)
            throw new DomainException("Cost name exceeds the maximum length.", "max_length");

        if (amount <= 0 || amount > MaxAmount)
            throw new DomainException("Cost amount must be positive.", "must_be_positive");

        Name = trimmed;
        Amount = Money.Round(amount);
        Financed = financed;
        CountsTowardCet = countsTowardCet;
    }
}
