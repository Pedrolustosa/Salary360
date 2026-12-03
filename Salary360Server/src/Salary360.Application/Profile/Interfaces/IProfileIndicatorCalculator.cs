using Salary360.Application.Profile.Dtos;

namespace Salary360.Application.Profile.Interfaces;

public interface IProfileIndicatorCalculator
{
    Task<ProfileIndicatorsDto> CalculateAsync(
        Guid userId,
        int year,
        int month,
        IReadOnlySet<string> grantedPermissions,
        CancellationToken cancellationToken = default);
}
