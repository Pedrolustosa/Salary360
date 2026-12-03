using Salary360.Domain.Enums;

namespace Salary360.Application.Profile.Commands;

public sealed record CategoryBudgetGroupInput(Guid CategoryId, BudgetGroup Group);
