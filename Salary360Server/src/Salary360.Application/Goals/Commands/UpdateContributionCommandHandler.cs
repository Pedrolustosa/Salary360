using Salary360.Application.Common.Exceptions;
using Salary360.Application.Goals.Dtos;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Goals.Commands;

public sealed class UpdateContributionCommandHandler(
    IGoalRepository goalRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time) : ICommandHandler<UpdateContributionCommand, GoalContributionDto>
{
    public async Task<GoalContributionDto> HandleAsync(
        UpdateContributionCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var goal = await goalRepository.GetByIdForUserAsync(request.GoalId, userId, cancellationToken)
            ?? throw new NotFoundException("Goal", request.GoalId, "goal_not_found");

        goal.UpdateContribution(
            request.ContributionId,
            request.Kind,
            request.Amount,
            request.Year,
            request.Month,
            request.Note,
            time.GetUtcNow().UtcDateTime);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var contribution = goal.Contributions.First(item => item.Id == request.ContributionId);
        return new GoalContributionDto(
            contribution.Id,
            contribution.Kind,
            contribution.Amount,
            contribution.Year,
            contribution.Month,
            contribution.Note,
            contribution.CreatedAtUtc);
    }
}
