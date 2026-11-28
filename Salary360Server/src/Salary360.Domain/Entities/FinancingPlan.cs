using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.Domain.Entities;

public sealed class FinancingPlan : AggregateRoot
{
    public const int MaxNameLength = 100;
    public const int MaxNotesLength = 500;
    public const int MaxPerUser = 50;
    public const int MaxProposals = 10;
    public const int MaxExtraPayments = 120;
    public const decimal MaxAmount = 999_999_999.99m;

    private readonly List<FinancingProposal> _proposals = [];
    private readonly List<FinancingExtraPayment> _extraPayments = [];

    private FinancingPlan()
    {
    }

    public FinancingPlan(
        Guid userId,
        string name,
        FinancedAssetType assetType,
        decimal assetValue,
        decimal downPayment,
        int termMonths,
        Guid? downPaymentGoalId,
        string? notes,
        DateTime createdAtUtc)
    {
        UserId = userId;
        Status = FinancingPlanStatus.Planning;
        CreatedAtUtc = createdAtUtc;
        ApplyStructural(name, assetType, assetValue, downPayment, termMonths, downPaymentGoalId, notes, createdAtUtc);
    }

    public Guid UserId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public FinancedAssetType AssetType { get; private set; }

    public decimal AssetValue { get; private set; }

    public decimal DownPayment { get; private set; }

    public int TermMonths { get; private set; }

    public Guid? DownPaymentGoalId { get; private set; }

    public string? Notes { get; private set; }

    public FinancingPlanStatus Status { get; private set; }

    public Guid? ContractedProposalId { get; private set; }

    public int? FirstInstallmentYear { get; private set; }

    public int? FirstInstallmentMonth { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public IReadOnlyCollection<FinancingProposal> Proposals => _proposals.AsReadOnly();

    public IReadOnlyCollection<FinancingExtraPayment> ExtraPayments => _extraPayments.AsReadOnly();

    public void Update(
        string name,
        FinancedAssetType assetType,
        decimal assetValue,
        decimal downPayment,
        int termMonths,
        Guid? downPaymentGoalId,
        string? notes,
        DateTime updatedAtUtc)
    {
        if (Status == FinancingPlanStatus.Contracted)
        {
            ApplyNameAndNotes(name, notes, updatedAtUtc);
            return;
        }

        ApplyStructural(name, assetType, assetValue, downPayment, termMonths, downPaymentGoalId, notes, updatedAtUtc);
    }

    public void Contract(Guid proposalId, int firstInstallmentYear, int firstInstallmentMonth, DateTime updatedAtUtc)
    {
        if (Status == FinancingPlanStatus.Contracted)
            throw new DomainException("Plan is already contracted.", "plan_contracted");

        if (_proposals.Count == 0)
            throw new DomainException("At least one proposal is required to contract.", "proposal_required");

        if (_proposals.All(proposal => proposal.Id != proposalId))
            throw new DomainException("Proposal was not found.", "proposal_not_found");

        if (firstInstallmentYear is < 1900 or > 2100)
            throw new DomainException("Year is out of range.", "invalid_year");

        if (firstInstallmentMonth is < 1 or > 12)
            throw new DomainException("Month is out of range.", "invalid_month");

        Status = FinancingPlanStatus.Contracted;
        ContractedProposalId = proposalId;
        FirstInstallmentYear = firstInstallmentYear;
        FirstInstallmentMonth = firstInstallmentMonth;
        UpdatedAtUtc = updatedAtUtc;
    }

    public void CancelContract(DateTime updatedAtUtc)
    {
        if (Status != FinancingPlanStatus.Contracted)
            throw new DomainException("Plan is not contracted.", "plan_not_contracted");

        Status = FinancingPlanStatus.Planning;
        ContractedProposalId = null;
        FirstInstallmentYear = null;
        FirstInstallmentMonth = null;
        _extraPayments.Clear();
        UpdatedAtUtc = updatedAtUtc;
    }

    public FinancingProposal AddProposal(
        string institution,
        AmortizationSystem amortizationSystem,
        RateKind rateKind,
        decimal ratePercent,
        decimal insurancePercentPerMonth,
        decimal monthlyFee,
        string? notes,
        IReadOnlyList<(string Name, decimal Amount, bool Financed, bool CountsTowardCet)> costs,
        DateTime updatedAtUtc)
    {
        EnsurePlanning();
        if (_proposals.Count >= MaxProposals)
            throw new DomainException("Too many proposals for this plan.", "too_many_proposals");

        EnsureUniqueInstitution(institution, null);

        var proposal = new FinancingProposal(
            Id,
            institution,
            amortizationSystem,
            rateKind,
            ratePercent,
            insurancePercentPerMonth,
            monthlyFee,
            notes,
            costs);
        _proposals.Add(proposal);
        UpdatedAtUtc = updatedAtUtc;
        return proposal;
    }

    public void UpdateProposal(
        Guid proposalId,
        string institution,
        AmortizationSystem amortizationSystem,
        RateKind rateKind,
        decimal ratePercent,
        decimal insurancePercentPerMonth,
        decimal monthlyFee,
        string? notes,
        IReadOnlyList<(string Name, decimal Amount, bool Financed, bool CountsTowardCet)> costs,
        DateTime updatedAtUtc)
    {
        EnsurePlanning();
        var proposal = FindProposal(proposalId);
        EnsureUniqueInstitution(institution, proposalId);
        proposal.Apply(
            institution,
            amortizationSystem,
            rateKind,
            ratePercent,
            insurancePercentPerMonth,
            monthlyFee,
            notes,
            costs);
        UpdatedAtUtc = updatedAtUtc;
    }

    public void RemoveProposal(Guid proposalId, DateTime updatedAtUtc)
    {
        EnsurePlanning();
        var proposal = FindProposal(proposalId);
        _proposals.Remove(proposal);
        UpdatedAtUtc = updatedAtUtc;
    }

    public FinancingExtraPayment AddExtraPayment(
        int year,
        int month,
        decimal amount,
        ExtraAmortizationEffect effect,
        DateTime createdAtUtc)
    {
        EnsureContracted();
        if (_extraPayments.Count >= MaxExtraPayments)
            throw new DomainException("Too many extra payments for this plan.", "too_many_extras");

        var extra = new FinancingExtraPayment(Id, year, month, amount, effect, createdAtUtc);
        _extraPayments.Add(extra);
        UpdatedAtUtc = createdAtUtc;
        return extra;
    }

    public void RemoveExtraPayment(Guid extraPaymentId, DateTime updatedAtUtc)
    {
        EnsureContracted();
        var extra = _extraPayments.FirstOrDefault(item => item.Id == extraPaymentId)
            ?? throw new DomainException("Extra payment was not found.", "extra_not_found");
        _extraPayments.Remove(extra);
        UpdatedAtUtc = updatedAtUtc;
    }

    public FinancingProposal GetContractedProposal()
    {
        EnsureContracted();
        return FindProposal(ContractedProposalId!.Value);
    }

    private void ApplyStructural(
        string name,
        FinancedAssetType assetType,
        decimal assetValue,
        decimal downPayment,
        int termMonths,
        Guid? downPaymentGoalId,
        string? notes,
        DateTime timestampUtc)
    {
        ApplyNameAndNotes(name, notes, timestampUtc);

        if (!Enum.IsDefined(assetType))
            throw new DomainException("Asset type is invalid.", "invalid_asset_type");

        if (assetValue <= 0 || assetValue > MaxAmount)
            throw new DomainException("Asset value must be positive.", "must_be_positive");

        if (downPayment < 0 || downPayment > MaxAmount)
            throw new DomainException("Down payment must be non-negative.", "must_be_non_negative");

        if (downPayment >= assetValue)
            throw new DomainException("Down payment exceeds asset value.", "down_payment_exceeds_value");

        if (termMonths < 1 || termMonths > 480)
            throw new DomainException("Term is invalid.", "invalid_term");

        AssetType = assetType;
        AssetValue = Money.Round(assetValue);
        DownPayment = Money.Round(downPayment);
        TermMonths = termMonths;
        DownPaymentGoalId = downPaymentGoalId;
    }

    private void ApplyNameAndNotes(string name, string? notes, DateTime timestampUtc)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Name is required.", "required");

        var trimmedName = name.Trim();
        if (trimmedName.Length > MaxNameLength)
            throw new DomainException("Name exceeds the maximum length.", "max_length");

        var trimmedNotes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        if (trimmedNotes is { Length: > MaxNotesLength })
            throw new DomainException("Notes exceed the maximum length.", "max_length");

        Name = trimmedName;
        Notes = trimmedNotes;
        UpdatedAtUtc = timestampUtc;
    }

    private void EnsurePlanning()
    {
        if (Status == FinancingPlanStatus.Contracted)
            throw new DomainException("Plan is contracted.", "plan_contracted");
    }

    private void EnsureContracted()
    {
        if (Status != FinancingPlanStatus.Contracted)
            throw new DomainException("Plan is not contracted.", "plan_not_contracted");
    }

    private FinancingProposal FindProposal(Guid proposalId)
        => _proposals.FirstOrDefault(proposal => proposal.Id == proposalId)
           ?? throw new DomainException("Proposal was not found.", "proposal_not_found");

    private void EnsureUniqueInstitution(string institution, Guid? excludingId)
    {
        var normalized = institution.Trim();
        var duplicate = _proposals.Any(proposal =>
            (excludingId is null || proposal.Id != excludingId)
            && string.Equals(proposal.Institution, normalized, StringComparison.OrdinalIgnoreCase));

        if (duplicate)
            throw new DomainException("Institution must be unique per plan.", "duplicate_institution");
    }
}
