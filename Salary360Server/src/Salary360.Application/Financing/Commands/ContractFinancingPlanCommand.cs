using Salary360.Application.Financing.Dtos;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Financing.Commands;

public sealed record ContractFinancingPlanCommand(
    Guid PlanId,
    Guid ProposalId,
    int FirstInstallmentYear,
    int FirstInstallmentMonth) : ICommand<FinancingPlanDetailDto>;
