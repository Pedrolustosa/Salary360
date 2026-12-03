using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Profile.Dtos;

namespace Salary360.Application.Profile.Queries;

public sealed record GetProfileIndicatorsQuery(int? Year, int? Month) : IQuery<ProfileIndicatorsDto>;
