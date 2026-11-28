using Salary360.Application.Financing.Dtos;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Commands;

public sealed record UpdateFinancingPlanCommand(
    Guid Id,
    string Name,
    FinancedAssetType AssetType,
    decimal AssetValue,
    decimal DownPayment,
    int TermMonths,
    Guid? DownPaymentGoalId,
    string? Notes) : ICommand<FinancingPlanListItemDto>;
