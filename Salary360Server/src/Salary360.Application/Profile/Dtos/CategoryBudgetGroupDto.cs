using Salary360.Domain.Enums;

namespace Salary360.Application.Profile.Dtos;

public sealed record CategoryBudgetGroupDto(Guid CategoryId, BudgetGroup Group);
