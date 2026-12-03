using Salary360.Application.Alerts.Dtos;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Alerts.Queries;

public sealed record GetAlertPreferencesQuery : IQuery<AlertPreferencesDto>;