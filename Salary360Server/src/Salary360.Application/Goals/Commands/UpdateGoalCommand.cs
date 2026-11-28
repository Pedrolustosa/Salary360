using Salary360.Application.Goals.Dtos;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Domain.Enums;

namespace Salary360.Application.Goals.Commands;

public sealed record UpdateGoalCommand(
    Guid Id,
    string Name,
    GoalType Type,
    decimal TargetAmount,
    decimal InitialAmount,
    int DeadlineYear,
    int DeadlineMonth,
    CategoryColor ColorKey,
    CategoryIcon IconKey,
    string? Notes) : ICommand<GoalListItemDto>;
