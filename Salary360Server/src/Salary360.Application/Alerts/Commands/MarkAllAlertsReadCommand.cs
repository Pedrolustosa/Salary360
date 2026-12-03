using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Alerts.Commands;

public sealed record MarkAllAlertsReadCommand : ICommand<int>;