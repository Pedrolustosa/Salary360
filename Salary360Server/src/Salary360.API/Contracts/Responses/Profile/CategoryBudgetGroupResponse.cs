using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Responses.Profile;

public sealed record CategoryBudgetGroupResponse(Guid CategoryId, BudgetGroup Group);
