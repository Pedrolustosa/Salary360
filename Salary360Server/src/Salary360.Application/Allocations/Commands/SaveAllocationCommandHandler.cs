using Salary360.Application.Allocations.Dtos;
using Salary360.Application.Common.Exceptions;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Allocations.Commands;

public sealed class SaveAllocationCommandHandler(
    ISalaryAllocationRepository allocationRepository,
    IGoalRepository goalRepository,
    IInvestmentRepository investmentRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time) : ICommandHandler<SaveAllocationCommand, SalaryAllocationDto>
{
    public async Task<SalaryAllocationDto> HandleAsync(
        SaveAllocationCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var now = time.GetUtcNow().UtcDateTime;
        var goalIds = request.Lines
            .Where(line => line.GoalId.HasValue)
            .Select(line => line.GoalId!.Value)
            .Distinct()
            .ToList();

        Dictionary<Guid, Goal> goalsById = [];
        if (goalIds.Count > 0)
        {
            foreach (var goalId in goalIds)
            {
                var goal = await goalRepository.GetByIdForUserAsync(goalId, userId, cancellationToken);
                if (goal is null)
                    throw new NotFoundException("Goal", goalId, "goal_not_found");

                if (goal.IsArchived || goal.IsCompleted)
                    throw new Domain.Common.DomainException("Goal cannot be linked.", "goal_not_linkable");

                goalsById[goalId] = goal;
            }
        }

        var investmentIds = request.Lines
            .Where(line => line.InvestmentId.HasValue)
            .Select(line => line.InvestmentId!.Value)
            .Distinct()
            .ToList();

        Dictionary<Guid, Investment> investmentsById = [];
        foreach (var investmentId in investmentIds)
        {
            var investment = await investmentRepository.GetByIdForUserAsync(investmentId, userId, cancellationToken);
            if (investment is null)
                throw new NotFoundException("Investment", investmentId, "investment_not_found");

            if (investment.IsArchived)
                throw new Domain.Common.DomainException("Investment cannot be linked.", "investment_not_linkable");

            investmentsById[investmentId] = investment;
        }

        foreach (var line in request.Lines)
        {
            if (line.GoalId.HasValue && line.Type != AllocationLineType.Reserve)
                throw new Domain.Common.DomainException("Only reserve lines can link to a goal.", "link_requires_reserve");

            if (line.InvestmentId.HasValue && line.Type != AllocationLineType.Investment)
                throw new Domain.Common.DomainException("Only investment lines can link to an investment.", "link_requires_investment");
        }

        var lines = request.Lines
            .Select(line => (line.Name.Trim(), line.Type, line.Amount, line.GoalId, line.InvestmentId))
            .ToList();

        var existing = await allocationRepository.GetByCompetenceAsync(
            userId, request.Year, request.Month, cancellationToken);

        if (existing is null)
        {
            existing = new SalaryAllocation(userId, request.Year, request.Month, lines, now);
            allocationRepository.Add(existing);
        }
        else
        {
            existing.Update(request.Year, request.Month, lines, now);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var goalNames = goalsById.ToDictionary(pair => pair.Key, pair => pair.Value.Name);
        var investmentNames = investmentsById.ToDictionary(pair => pair.Key, pair => pair.Value.Name);
        return existing.ToDto(goalNames, investmentNames);
    }
}
