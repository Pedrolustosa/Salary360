using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.Domain.Entities;

public sealed class Goal : AggregateRoot
{
    public const int MaxNameLength = 100;
    public const int MaxNotesLength = 500;
    public const int MaxPerUser = 100;
    public const int MaxContributions = 1000;
    public const int MaxDeadlineMonthsAhead = 600;
    public const decimal MaxAmount = 999_999_999.99m;

    private readonly List<GoalContribution> _contributions = [];

    private Goal()
    {
    }

    public Goal(
        Guid userId,
        string name,
        GoalType type,
        decimal targetAmount,
        decimal initialAmount,
        int startYear,
        int startMonth,
        int deadlineYear,
        int deadlineMonth,
        CategoryColor colorKey,
        CategoryIcon iconKey,
        string? notes,
        DateTime createdAtUtc)
    {
        UserId = userId;
        StartYear = startYear;
        StartMonth = startMonth;
        CreatedAtUtc = createdAtUtc;
        Apply(name, type, targetAmount, initialAmount, deadlineYear, deadlineMonth, colorKey, iconKey, notes, createdAtUtc);
    }

    public Guid UserId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public GoalType Type { get; private set; }

    public decimal TargetAmount { get; private set; }

    public decimal InitialAmount { get; private set; }

    public int StartYear { get; private set; }

    public int StartMonth { get; private set; }

    public int DeadlineYear { get; private set; }

    public int DeadlineMonth { get; private set; }

    public CategoryColor ColorKey { get; private set; }

    public CategoryIcon IconKey { get; private set; }

    public string? Notes { get; private set; }

    public bool IsArchived { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public IReadOnlyCollection<GoalContribution> Contributions => _contributions.AsReadOnly();

    public decimal SavedAmount
    {
        get
        {
            var deposits = _contributions
                .Where(contribution => contribution.Kind == ContributionKind.Deposit)
                .Sum(contribution => contribution.Amount);
            var withdrawals = _contributions
                .Where(contribution => contribution.Kind == ContributionKind.Withdrawal)
                .Sum(contribution => contribution.Amount);
            return Money.Round(InitialAmount + deposits - withdrawals);
        }
    }

    public decimal RemainingAmount
    {
        get
        {
            var remaining = TargetAmount - SavedAmount;
            return remaining <= 0 ? 0m : Money.Round(remaining);
        }
    }

    public decimal Progress
    {
        get
        {
            if (TargetAmount <= 0)
                return 0m;

            return SavedAmount / TargetAmount;
        }
    }

    public bool IsCompleted => SavedAmount >= TargetAmount;

    public void Update(
        string name,
        GoalType type,
        decimal targetAmount,
        decimal initialAmount,
        int deadlineYear,
        int deadlineMonth,
        CategoryColor colorKey,
        CategoryIcon iconKey,
        string? notes,
        DateTime updatedAtUtc)
        => Apply(name, type, targetAmount, initialAmount, deadlineYear, deadlineMonth, colorKey, iconKey, notes, updatedAtUtc);

    public void SetArchived(bool archived, DateTime updatedAtUtc)
    {
        IsArchived = archived;
        UpdatedAtUtc = updatedAtUtc;
    }

    public GoalContribution AddContribution(
        ContributionKind kind,
        decimal amount,
        int year,
        int month,
        string? note,
        DateTime createdAtUtc)
    {
        EnsureNotArchived();
        if (_contributions.Count >= MaxContributions)
            throw new DomainException("Too many contributions for this goal.", "too_many_contributions");

        var contribution = new GoalContribution(Id, kind, amount, year, month, note, createdAtUtc);
        EnsureSavedNonNegative(contribution, null);
        _contributions.Add(contribution);
        UpdatedAtUtc = createdAtUtc;
        return contribution;
    }

    public void UpdateContribution(
        Guid contributionId,
        ContributionKind kind,
        decimal amount,
        int year,
        int month,
        string? note,
        DateTime updatedAtUtc)
    {
        EnsureNotArchived();
        var contribution = _contributions.FirstOrDefault(item => item.Id == contributionId)
            ?? throw new DomainException("Contribution was not found.", "not_found");

        var previousKind = contribution.Kind;
        var previousAmount = contribution.Amount;
        var previousYear = contribution.Year;
        var previousMonth = contribution.Month;
        var previousNote = contribution.Note;

        contribution.Apply(kind, amount, year, month, note);
        try
        {
            EnsureSavedNonNegative(null, null);
        }
        catch
        {
            contribution.Apply(previousKind, previousAmount, previousYear, previousMonth, previousNote);
            throw;
        }

        UpdatedAtUtc = updatedAtUtc;
    }

    public void RemoveContribution(Guid contributionId, DateTime updatedAtUtc)
    {
        EnsureNotArchived();
        var contribution = _contributions.FirstOrDefault(item => item.Id == contributionId)
            ?? throw new DomainException("Contribution was not found.", "not_found");

        _contributions.Remove(contribution);
        if (SavedAmount < 0)
        {
            _contributions.Add(contribution);
            throw new DomainException("Withdrawal would leave saved amount below zero.", "insufficient_saved");
        }

        UpdatedAtUtc = updatedAtUtc;
    }

    private void Apply(
        string name,
        GoalType type,
        decimal targetAmount,
        decimal initialAmount,
        int deadlineYear,
        int deadlineMonth,
        CategoryColor colorKey,
        CategoryIcon iconKey,
        string? notes,
        DateTime timestampUtc)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Name is required.", "required");

        var trimmedName = name.Trim();
        if (trimmedName.Length > MaxNameLength)
            throw new DomainException("Name exceeds the maximum length.", "max_length");

        if (!Enum.IsDefined(type))
            throw new DomainException("Goal type is invalid.", "invalid_goal_type");

        if (targetAmount <= 0 || targetAmount > MaxAmount)
            throw new DomainException("Target amount must be positive.", "must_be_positive");

        if (initialAmount < 0 || initialAmount > MaxAmount)
            throw new DomainException("Initial amount is invalid.", "must_be_positive");

        if (deadlineYear is < 1900 or > 2100)
            throw new DomainException("Year is out of range.", "invalid_year");

        if (deadlineMonth is < 1 or > 12)
            throw new DomainException("Month is out of range.", "invalid_month");

        if (!Enum.IsDefined(colorKey))
            throw new DomainException("Color is invalid.", "invalid_color");

        if (!Enum.IsDefined(iconKey))
            throw new DomainException("Icon is invalid.", "invalid_icon");

        var trimmedNotes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        if (trimmedNotes is { Length: > MaxNotesLength })
            throw new DomainException("Notes exceed the maximum length.", "max_length");

        Name = trimmedName;
        Type = type;
        TargetAmount = Money.Round(targetAmount);
        InitialAmount = Money.Round(initialAmount);
        DeadlineYear = deadlineYear;
        DeadlineMonth = deadlineMonth;
        ColorKey = colorKey;
        IconKey = iconKey;
        Notes = trimmedNotes;
        UpdatedAtUtc = timestampUtc;

        if (SavedAmount < 0)
            throw new DomainException("Withdrawal would leave saved amount below zero.", "insufficient_saved");
    }

    private void EnsureNotArchived()
    {
        if (IsArchived)
            throw new DomainException("Goal is archived.", "goal_archived");
    }

    private void EnsureSavedNonNegative(GoalContribution? pendingAdd, Guid? excludingId)
    {
        var deposits = _contributions
            .Where(contribution => excludingId is null || contribution.Id != excludingId)
            .Where(contribution => contribution.Kind == ContributionKind.Deposit)
            .Sum(contribution => contribution.Amount);
        var withdrawals = _contributions
            .Where(contribution => excludingId is null || contribution.Id != excludingId)
            .Where(contribution => contribution.Kind == ContributionKind.Withdrawal)
            .Sum(contribution => contribution.Amount);

        if (pendingAdd is not null)
        {
            if (pendingAdd.Kind == ContributionKind.Deposit)
                deposits += pendingAdd.Amount;
            else
                withdrawals += pendingAdd.Amount;
        }

        if (Money.Round(InitialAmount + deposits - withdrawals) < 0)
            throw new DomainException("Withdrawal would leave saved amount below zero.", "insufficient_saved");
    }
}
