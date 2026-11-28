using Salary360.Application.Financing.Dtos;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Financing.Commands;

public sealed record SyncFinancingExpensesCommand(Guid PlanId) : ICommand<SyncFinancingExpensesResultDto>;
