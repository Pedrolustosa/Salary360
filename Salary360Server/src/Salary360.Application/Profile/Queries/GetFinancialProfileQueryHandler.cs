using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Application.Profile.Dtos;
using Salary360.Application.Profile.Interfaces;

namespace Salary360.Application.Profile.Queries;

public sealed class GetFinancialProfileQueryHandler(
    IFinancialProfileRepository repository,
    IFinancialProfileDefaults defaults,
    ICurrentUser currentUser) : IQueryHandler<GetFinancialProfileQuery, FinancialProfileDto>
{
    public async Task<FinancialProfileDto> HandleAsync(
        GetFinancialProfileQuery request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var profile = await repository.GetByUserIdAsync(userId, cancellationToken);
        if (profile is null)
            return defaults.Create();

        var groups = await repository.ListGroupsAsync(userId, cancellationToken);
        return profile.ToDto(groups);
    }
}
