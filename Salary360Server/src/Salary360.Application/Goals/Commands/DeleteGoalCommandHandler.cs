using Salary360.Application.Common.Exceptions;
using Salary360.Application.Goals.Dtos;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Goals.Commands;

public sealed class DeleteGoalCommandHandler(
    IGoalRepository goalRepository,
    ISalaryAllocationRepository allocationRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : ICommandHandler<DeleteGoalCommand, DeleteGoalResultDto>
{
    public async Task<DeleteGoalResultDto> HandleAsync(
        DeleteGoalCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var goal = await goalRepository.GetByIdForUserAsync(request.Id, userId, cancellationToken)
            ?? throw new NotFoundException("Goal", request.Id, "goal_not_found");

        var unlinked = await allocationRepository.UnlinkGoalAsync(goal.Id, cancellationToken);
        goalRepository.Remove(goal);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new DeleteGoalResultDto(request.Id, unlinked);
    }
}
