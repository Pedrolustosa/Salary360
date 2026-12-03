using Salary360.Application.Common;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Profile.Dtos;
using Salary360.Application.Profile.Interfaces;

namespace Salary360.Application.Profile.Queries;

public sealed class GetProfileIndicatorsQueryHandler(
    IProfileIndicatorCalculator calculator,
    ICurrentUser currentUser,
    ICurrentUserPermissions permissions,
    TimeProvider time) : IQueryHandler<GetProfileIndicatorsQuery, ProfileIndicatorsDto>
{
    public Task<ProfileIndicatorsDto> HandleAsync(
        GetProfileIndicatorsQuery request, CancellationToken cancellationToken = default)
    {
        var (currentYear, currentMonth) = Competence.Current(time);
        var year = request.Year ?? currentYear;
        var month = request.Month ?? currentMonth;
        var granted = AppPermissions.All
            .Where(permissions.HasPermission)
            .ToHashSet(StringComparer.Ordinal);
        return calculator.CalculateAsync(currentUser.GetUserId(), year, month, granted, cancellationToken);
    }
}
