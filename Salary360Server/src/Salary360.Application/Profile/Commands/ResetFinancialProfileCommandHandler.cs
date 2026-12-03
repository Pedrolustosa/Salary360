using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Profile.Commands;

public sealed class ResetFinancialProfileCommandHandler(
    IFinancialProfileRepository repository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : ICommandHandler<ResetFinancialProfileCommand, bool>
{
    public async Task<bool> HandleAsync(
        ResetFinancialProfileCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var profile = await repository.GetByUserIdAsync(userId, cancellationToken);
        if (profile is not null)
            repository.Remove(profile);

        await repository.ReplaceGroupsAsync(userId, [], cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
