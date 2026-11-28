using Salary360.Application.Goals.Dtos;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Domain.Enums;

namespace Salary360.Application.Goals.Commands;

public sealed record AddContributionCommand(
    Guid GoalId,
    ContributionKind Kind,
    decimal Amount,
    int Year,
    int Month,
    string? Note) : ICommand<GoalContributionDto>;
