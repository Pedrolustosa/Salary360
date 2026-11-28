using Salary360.Application.Financing.Dtos;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Commands;

public sealed record AddFinancingExtraPaymentCommand(
    Guid PlanId,
    int Year,
    int Month,
    decimal Amount,
    ExtraAmortizationEffect Effect) : ICommand<FinancingExtraPaymentDto>;
