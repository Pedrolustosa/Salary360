using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Requests.Profile;

public sealed record CategoryBudgetGroupRequest(Guid CategoryId, BudgetGroup Group);
