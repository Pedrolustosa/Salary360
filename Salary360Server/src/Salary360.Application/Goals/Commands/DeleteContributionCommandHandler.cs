using Salary360.Application.Common.Exceptions;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Goals.Commands;

public sealed class DeleteContributionCommandHandler(
    IGoalRepository goalRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time) : ICommandHandler<DeleteContributionCommand, bool>
{
    public async Task<bool> HandleAsync(
        DeleteContributionCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var goal = await goalRepository.GetByIdForUserAsync(request.GoalId, userId, cancellationToken)
            ?? throw new NotFoundException("Goal", request.GoalId, "goal_not_found");

        goal.RemoveContribution(request.ContributionId, time.GetUtcNow().UtcDateTime);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
