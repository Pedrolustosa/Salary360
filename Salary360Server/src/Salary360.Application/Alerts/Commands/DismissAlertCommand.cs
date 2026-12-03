using Salary360.Application.Alerts.Dtos;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Alerts.Commands;

public sealed record DismissAlertCommand(Guid AlertId) : ICommand<AlertDto>;