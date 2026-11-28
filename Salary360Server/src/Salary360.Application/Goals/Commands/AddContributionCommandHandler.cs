using Salary360.Application.Common.Exceptions;
using Salary360.Application.Goals.Dtos;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Goals.Commands;

public sealed class AddContributionCommandHandler(
    IGoalRepository goalRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time) : ICommandHandler<AddContributionCommand, GoalContributionDto>
{
    public async Task<GoalContributionDto> HandleAsync(
        AddContributionCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var goal = await goalRepository.GetByIdForUserAsync(request.GoalId, userId, cancellationToken)
            ?? throw new NotFoundException("Goal", request.GoalId, "goal_not_found");

        var contribution = goal.AddContribution(
            request.Kind,
            request.Amount,
            request.Year,
            request.Month,
            request.Note,
            time.GetUtcNow().UtcDateTime);
        goalRepository.AddContribution(contribution);

        await unitOfWork.SaveChangesAsync(cancellationToken);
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
