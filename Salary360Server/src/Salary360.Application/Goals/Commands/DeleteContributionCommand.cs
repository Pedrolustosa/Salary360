using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Goals.Commands;

public sealed record DeleteContributionCommand(Guid GoalId, Guid ContributionId) : ICommand<bool>;
