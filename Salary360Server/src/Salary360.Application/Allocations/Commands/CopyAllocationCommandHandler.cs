using Salary360.Application.Allocations.Dtos;
using Salary360.Application.Common.Exceptions;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Entities;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Allocations.Commands;

public sealed class CopyAllocationCommandHandler(
    ISalaryAllocationRepository allocationRepository,
    IGoalRepository goalRepository,
    IInvestmentRepository investmentRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time) : ICommandHandler<CopyAllocationCommand, CopyAllocationResultDto>
{
    public async Task<CopyAllocationResultDto> HandleAsync(
        CopyAllocationCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var now = time.GetUtcNow().UtcDateTime;
        var source = await allocationRepository.GetByCompetenceAsync(
            userId, request.FromYear, request.FromMonth, cancellationToken)
            ?? throw new NotFoundException(
                "SalaryAllocation", $"{request.FromYear}-{request.FromMonth:D2}", "not_found");

        var target = await allocationRepository.GetByCompetenceAsync(
            userId, request.ToYear, request.ToMonth, cancellationToken);

        var linkable = (await goalRepository.ListActiveLinkableAsync(userId, cancellationToken))
            .Select(goal => goal.Id)
            .ToHashSet();

        var linkableInvestments = (await investmentRepository.ListActiveLinkableAsync(userId, cancellationToken))
            .Select(investment => investment.Id)
            .ToHashSet();

        var dropped = 0;
        var lines = source.Lines
            .OrderBy(line => line.Order)
            .Select(line =>
            {
                Guid? goalId = line.GoalId;
                if (goalId.HasValue && !linkable.Contains(goalId.Value))
                {
                    dropped++;
                    goalId = null;
                }

                Guid? investmentId = line.InvestmentId;
                if (investmentId.HasValue && !linkableInvestments.Contains(investmentId.Value))
                {
                    dropped++;
                    investmentId = null;
                }

                return (line.Name, line.Type, line.Amount, goalId, investmentId);
            })
            .ToList();

        if (target is null)
        {
            target = new SalaryAllocation(userId, request.ToYear, request.ToMonth, lines, now);
            allocationRepository.Add(target);
        }
        else
        {
            target.Update(request.ToYear, request.ToMonth, lines, now);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new CopyAllocationResultDto(lines.Count, dropped);
    }
}
