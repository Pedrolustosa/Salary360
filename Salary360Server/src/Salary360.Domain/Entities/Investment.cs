using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.Domain.Entities;

public sealed class Investment : AggregateRoot
{
    public const int MaxNameLength = 100;
    public const int MaxInstitutionLength = 100;
    public const int MaxNotesLength = 500;
    public const int MaxPerUser = 100;
    public const int MaxMovements = 2000;
    public const int MaxValuations = 600;
    public const decimal MaxAmount = 999_999_999.99m;

    private readonly List<InvestmentMovement> _movements = [];
    private readonly List<InvestmentValuation> _valuations = [];

    private Investment()
    {
    }

    public Investment(
        Guid userId,
        string name,
        InvestmentType type,
        string? institution,
        CategoryColor colorKey,
        CategoryIcon iconKey,
        string? notes,
        DateTime createdAtUtc)
    {
        UserId = userId;
        CreatedAtUtc = createdAtUtc;
        Apply(name, type, institution, colorKey, iconKey, notes, createdAtUtc);
    }

    public Guid UserId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public InvestmentType Type { get; private set; }

    public string? Institution { get; private set; }

    public CategoryColor ColorKey { get; private set; }

    public CategoryIcon IconKey { get; private set; }

    public string? Notes { get; private set; }

    public bool IsArchived { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public IReadOnlyCollection<InvestmentMovement> Movements => _movements.AsReadOnly();

    public IReadOnlyCollection<InvestmentValuation> Valuations => _valuations.AsReadOnly();

    public decimal NetInvested
    {
        get
        {
            var contributions = _movements
                .Where(movement => movement.Kind == MovementKind.Contribution)
                .Sum(movement => movement.Amount);
            var withdrawals = _movements
                .Where(movement => movement.Kind == MovementKind.Withdrawal)
                .Sum(movement => movement.Amount);
            return Money.Round(contributions - withdrawals);
        }
    }

    public decimal CurrentValue
    {
        get
        {
            var latest = LatestValuation();
            return latest is null ? NetInvested : latest.MarketValue;
        }
    }

    public decimal Result => Money.Round(CurrentValue - NetInvested);

    public bool IsEstimatedFromCost => LatestValuation() is null;

    public InvestmentValuation? LatestValuation()
        => _valuations
            .OrderByDescending(valuation => valuation.Year)
            .ThenByDescending(valuation => valuation.Month)
            .ThenByDescending(valuation => valuation.UpdatedAtUtc)
            .FirstOrDefault();

    public void Update(
        string name,
        InvestmentType type,
        string? institution,
        CategoryColor colorKey,
        CategoryIcon iconKey,
        string? notes,
        DateTime updatedAtUtc)
        => Apply(name, type, institution, colorKey, iconKey, notes, updatedAtUtc);

    public void SetArchived(bool archived, DateTime updatedAtUtc)
    {
        IsArchived = archived;
        UpdatedAtUtc = updatedAtUtc;
    }

    public InvestmentMovement AddMovement(
        MovementKind kind,
        decimal amount,
        int year,
        int month,
        string? note,
        DateTime createdAtUtc)
    {
        EnsureNotArchived();
        if (_movements.Count >= MaxMovements)
            throw new DomainException("Too many movements for this investment.", "too_many_movements");

        var movement = new InvestmentMovement(Id, kind, amount, year, month, note, createdAtUtc);
        EnsureSufficientBalance(movement, null, year, month);
        _movements.Add(movement);
        UpdatedAtUtc = createdAtUtc;
        return movement;
    }

    public void UpdateMovement(
        Guid movementId,
        MovementKind kind,
        decimal amount,
        int year,
        int month,
        string? note,
        DateTime updatedAtUtc)
    {
        EnsureNotArchived();
        var movement = _movements.FirstOrDefault(item => item.Id == movementId)
            ?? throw new DomainException("Movement was not found.", "not_found");

        var previousKind = movement.Kind;
        var previousAmount = movement.Amount;
        var previousYear = movement.Year;
        var previousMonth = movement.Month;
        var previousNote = movement.Note;

        movement.Apply(kind, amount, year, month, note);
        try
        {
            EnsureAllWithdrawalsValid();
        }
        catch
        {
            movement.Apply(previousKind, previousAmount, previousYear, previousMonth, previousNote);
            throw;
        }

        UpdatedAtUtc = updatedAtUtc;
    }

    public void RemoveMovement(Guid movementId, DateTime updatedAtUtc)
    {
        EnsureNotArchived();
        var movement = _movements.FirstOrDefault(item => item.Id == movementId)
            ?? throw new DomainException("Movement was not found.", "not_found");

        _movements.Remove(movement);
        try
        {
            EnsureAllWithdrawalsValid();
        }
        catch
        {
            _movements.Add(movement);
            throw;
        }

        UpdatedAtUtc = updatedAtUtc;
    }

    public InvestmentValuation SetValuation(int year, int month, decimal marketValue, DateTime timestampUtc)
    {
        EnsureNotArchived();
        if (year is < 1900 or > 2100)
            throw new DomainException("Year is out of range.", "invalid_year");

        if (month is < 1 or > 12)
            throw new DomainException("Month is out of range.", "invalid_month");

        var existing = _valuations.FirstOrDefault(valuation => valuation.Year == year && valuation.Month == month);
        if (existing is not null)
        {
            var previousMarketValue = existing.MarketValue;
            var previousUpdatedAtUtc = existing.UpdatedAtUtc;
            existing.Apply(marketValue, timestampUtc);
            try
            {
                EnsureAllWithdrawalsValid();
            }
            catch
            {
                existing.Apply(previousMarketValue, previousUpdatedAtUtc);
                throw;
            }

            UpdatedAtUtc = timestampUtc;
            return existing;
        }

        if (_valuations.Count >= MaxValuations)
            throw new DomainException("Too many valuations for this investment.", "too_many_valuations");

        var valuation = new InvestmentValuation(Id, year, month, marketValue, timestampUtc);
        _valuations.Add(valuation);
        try
        {
            EnsureAllWithdrawalsValid();
        }
        catch
        {
            _valuations.Remove(valuation);
            throw;
        }

        UpdatedAtUtc = timestampUtc;
        return valuation;
    }

    public void RemoveValuation(Guid valuationId, DateTime updatedAtUtc)
    {
        EnsureNotArchived();
        var valuation = _valuations.FirstOrDefault(item => item.Id == valuationId)
            ?? throw new DomainException("Valuation was not found.", "not_found");

        _valuations.Remove(valuation);
        try
        {
            EnsureAllWithdrawalsValid();
        }
        catch
        {
            _valuations.Add(valuation);
            throw;
        }

        UpdatedAtUtc = updatedAtUtc;
    }

    public decimal NetInvestedUntil(int year, int month)
    {
        var contributions = _movements
            .Where(movement => IsOnOrBefore(movement.Year, movement.Month, year, month))
            .Where(movement => movement.Kind == MovementKind.Contribution)
            .Sum(movement => movement.Amount);
        var withdrawals = _movements
            .Where(movement => IsOnOrBefore(movement.Year, movement.Month, year, month))
            .Where(movement => movement.Kind == MovementKind.Withdrawal)
            .Sum(movement => movement.Amount);
        return Money.Round(contributions - withdrawals);
    }

    public decimal KnownValueAt(int year, int month)
    {
        var valuation = _valuations
            .Where(item => IsOnOrBefore(item.Year, item.Month, year, month))
            .OrderByDescending(item => item.Year)
            .ThenByDescending(item => item.Month)
            .FirstOrDefault();

        return valuation?.MarketValue ?? NetInvestedUntil(year, month);
    }

    private void Apply(
        string name,
        InvestmentType type,
        string? institution,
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
            throw new DomainException("Investment type is invalid.", "invalid_investment_type");

        var trimmedInstitution = string.IsNullOrWhiteSpace(institution) ? null : institution.Trim();
        if (trimmedInstitution is { Length: > MaxInstitutionLength })
            throw new DomainException("Institution exceeds the maximum length.", "max_length");

        if (!Enum.IsDefined(colorKey))
            throw new DomainException("Color is invalid.", "invalid_color");

        if (!Enum.IsDefined(iconKey))
            throw new DomainException("Icon is invalid.", "invalid_icon");

        var trimmedNotes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        if (trimmedNotes is { Length: > MaxNotesLength })
            throw new DomainException("Notes exceed the maximum length.", "max_length");

        Name = trimmedName;
        Type = type;
        Institution = trimmedInstitution;
        ColorKey = colorKey;
        IconKey = iconKey;
        Notes = trimmedNotes;
        UpdatedAtUtc = timestampUtc;
    }

    private void EnsureNotArchived()
    {
        if (IsArchived)
            throw new DomainException("Investment is archived.", "investment_archived");
    }

    private void EnsureSufficientBalance(
        InvestmentMovement? pendingAdd,
        Guid? excludingId,
        int competenceYear,
        int competenceMonth)
    {
        if (pendingAdd is null || pendingAdd.Kind != MovementKind.Withdrawal)
            return;

        var known = KnownBalanceExcluding(excludingId, competenceYear, competenceMonth);
        if (Money.Round(pendingAdd.Amount) > known)
            throw new DomainException("Withdrawal exceeds known balance.", "insufficient_balance");
    }

    private void EnsureAllWithdrawalsValid()
    {
        foreach (var movement in _movements.Where(item => item.Kind == MovementKind.Withdrawal))
        {
            var known = KnownBalanceExcluding(movement.Id, movement.Year, movement.Month);
            if (Money.Round(movement.Amount) > known)
                throw new DomainException("Withdrawal exceeds known balance.", "insufficient_balance");
        }
    }

    private decimal KnownBalanceExcluding(Guid? excludingId, int year, int month)
    {
        var valuation = _valuations
            .Where(item => IsOnOrBefore(item.Year, item.Month, year, month))
            .OrderByDescending(item => item.Year)
            .ThenByDescending(item => item.Month)
            .FirstOrDefault();

        if (valuation is not null)
        {
            var contributionsAfter = _movements
                .Where(movement => excludingId is null || movement.Id != excludingId)
                .Where(movement => IsAfter(movement.Year, movement.Month, valuation.Year, valuation.Month))
                .Where(movement => IsOnOrBefore(movement.Year, movement.Month, year, month))
                .Where(movement => movement.Kind == MovementKind.Contribution)
                .Sum(movement => movement.Amount);

            var withdrawalsSinceValuation = _movements
                .Where(movement => excludingId is null || movement.Id != excludingId)
                .Where(movement => movement.Kind == MovementKind.Withdrawal)
                .Where(movement => IsOnOrBefore(movement.Year, movement.Month, year, month))
                .Where(movement =>
                    IsAfter(movement.Year, movement.Month, valuation.Year, valuation.Month)
                    || (movement.Year == valuation.Year && movement.Month == valuation.Month))
                .Sum(movement => movement.Amount);

            return Money.Round(valuation.MarketValue + contributionsAfter - withdrawalsSinceValuation);
        }

        var contributions = _movements
            .Where(movement => excludingId is null || movement.Id != excludingId)
            .Where(movement => IsOnOrBefore(movement.Year, movement.Month, year, month))
            .Where(movement => movement.Kind == MovementKind.Contribution)
            .Sum(movement => movement.Amount);
        var withdrawals = _movements
            .Where(movement => excludingId is null || movement.Id != excludingId)
            .Where(movement => IsOnOrBefore(movement.Year, movement.Month, year, month))
            .Where(movement => movement.Kind == MovementKind.Withdrawal)
            .Sum(movement => movement.Amount);
        return Money.Round(contributions - withdrawals);
    }

    private static bool IsOnOrBefore(int year, int month, int otherYear, int otherMonth)
        => year < otherYear || (year == otherYear && month <= otherMonth);

    private static bool IsAfter(int year, int month, int otherYear, int otherMonth)
        => year > otherYear || (year == otherYear && month > otherMonth);
}

