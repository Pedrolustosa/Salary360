using Salary360.Application.Common;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Financing.Commands;

public sealed record DeleteFinancingProposalCommand(Guid PlanId, Guid ProposalId) : ICommand<Unit>;
