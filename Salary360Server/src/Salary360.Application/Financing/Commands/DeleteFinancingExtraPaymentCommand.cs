using Salary360.Application.Common;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Financing.Commands;

public sealed record DeleteFinancingExtraPaymentCommand(Guid PlanId, Guid ExtraPaymentId) : ICommand<Unit>;
