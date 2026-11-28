using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.Domain.Entities;

public sealed class FinancingProposal : Entity
{
    public const int MaxInstitutionLength = 100;
    public const int MaxNotesLength = 300;
    public const int MaxCosts = 20;
    public const decimal MaxAmount = 999_999_999.99m;

    private readonly List<FinancingCost> _costs = [];

    private FinancingProposal()
    {
    }

    internal FinancingProposal(
        Guid planId,
        string institution,
        AmortizationSystem amortizationSystem,
        RateKind rateKind,
        decimal ratePercent,
        decimal insurancePercentPerMonth,
        decimal monthlyFee,
        string? notes,
        IReadOnlyList<(string Name, decimal Amount, bool Financed, bool CountsTowardCet)> costs)
    {
        PlanId = planId;
        Apply(institution, amortizationSystem, rateKind, ratePercent, insurancePercentPerMonth, monthlyFee, notes, costs);
    }

    public Guid PlanId { get; private set; }

    public string Institution { get; private set; } = string.Empty;

    public AmortizationSystem AmortizationSystem { get; private set; }

    public RateKind RateKind { get; private set; }

    public decimal RatePercent { get; private set; }

    public decimal InsurancePercentPerMonth { get; private set; }

    public decimal MonthlyFee { get; private set; }

    public string? Notes { get; private set; }

    public IReadOnlyCollection<FinancingCost> Costs => _costs.AsReadOnly();

    internal void Apply(
        string institution,
        AmortizationSystem amortizationSystem,
        RateKind rateKind,
        decimal ratePercent,
        decimal insurancePercentPerMonth,
        decimal monthlyFee,
        string? notes,
        IReadOnlyList<(string Name, decimal Amount, bool Financed, bool CountsTowardCet)> costs)
    {
        if (string.IsNullOrWhiteSpace(institution))
            throw new DomainException("Institution is required.", "required");

        var trimmedInstitution = institution.Trim();
        if (trimmedInstitution.Length > MaxInstitutionLength)
            throw new DomainException("Institution exceeds the maximum length.", "max_length");

        if (!Enum.IsDefined(amortizationSystem))
            throw new DomainException("Amortization system is invalid.", "invalid_system");

        if (!Enum.IsDefined(rateKind))
            throw new DomainException("Rate kind is invalid.", "invalid_rate_kind");

        if (ratePercent <= 0)
            throw new DomainException("Rate must be positive.", "must_be_positive");

        if (insurancePercentPerMonth < 0)
            throw new DomainException("Insurance must be non-negative.", "must_be_non_negative");

        if (monthlyFee < 0 || monthlyFee > MaxAmount)
            throw new DomainException("Monthly fee is invalid.", "must_be_non_negative");

        var trimmedNotes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        if (trimmedNotes is { Length: > MaxNotesLength })
            throw new DomainException("Notes exceed the maximum length.", "max_length");

        if (costs.Count > MaxCosts)
            throw new DomainException("Too many costs for this proposal.", "too_many_costs");

        Institution = trimmedInstitution;
        AmortizationSystem = amortizationSystem;
        RateKind = rateKind;
        RatePercent = ratePercent;
        InsurancePercentPerMonth = insurancePercentPerMonth;
        MonthlyFee = Money.Round(monthlyFee);
        Notes = trimmedNotes;

        _costs.Clear();
        foreach (var cost in costs)
            _costs.Add(new FinancingCost(Id, cost.Name, cost.Amount, cost.Financed, cost.CountsTowardCet));
    }
}
