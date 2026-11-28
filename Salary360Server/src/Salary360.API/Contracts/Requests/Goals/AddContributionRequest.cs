using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Requests.Goals;

public sealed record AddContributionRequest(
    ContributionKind Kind,
    decimal Amount,
    int Year,
    int Month,
    string? Note);
