using Salary360.Application.Financing.Dtos;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Financing.Commands;

public sealed record CancelFinancingContractCommand(Guid PlanId) : ICommand<FinancingPlanDetailDto>;
