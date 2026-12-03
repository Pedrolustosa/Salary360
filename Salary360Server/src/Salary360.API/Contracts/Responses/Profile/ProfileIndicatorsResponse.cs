namespace Salary360.API.Contracts.Responses.Profile;

public sealed record ProfileIndicatorsResponse(
    int Year,
    int Month,
    bool IsDefault,
    LevelIndicatorResponse? EmergencyReserve,
    LevelIndicatorResponse? SavingsRate,
    AdherenceResponse? BudgetAdherence,
    IReadOnlyList<string> OmittedIndicators);
