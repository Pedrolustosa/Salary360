using Salary360.Application.Goals.Dtos;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Goals.Commands;

public sealed record DeleteGoalCommand(Guid Id) : ICommand<DeleteGoalResultDto>;
