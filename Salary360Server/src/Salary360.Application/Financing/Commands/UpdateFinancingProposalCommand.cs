using Salary360.Application.Financing.Dtos;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Commands;

public sealed record UpdateFinancingProposalCommand(
    Guid PlanId,
    Guid ProposalId,
    string Institution,
    AmortizationSystem AmortizationSystem,
    RateKind RateKind,
    decimal RatePercent,
    decimal InsurancePercentPerMonth,
    decimal MonthlyFee,
    string? Notes,
    IReadOnlyList<FinancingCostInputDto> Costs) : ICommand<FinancingProposalSummaryDto>;
