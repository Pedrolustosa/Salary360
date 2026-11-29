using Salary360.Application.Allocations.Dtos;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;

namespace Salary360.Application.Allocations.Queries;

public sealed class GetAllocationQueryHandler(
    ISalaryAllocationRepository allocationRepository,
    IGoalRepository goalRepository,
    IInvestmentRepository investmentRepository,
    ICurrentUser currentUser) : IQueryHandler<GetAllocationQuery, SalaryAllocationDto?>
{
    public async Task<SalaryAllocationDto?> HandleAsync(
        GetAllocationQuery request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var allocation = await allocationRepository.GetByCompetenceAsync(
            userId, request.Year, request.Month, cancellationToken);
        if (allocation is null)
            return null;

        var goalIds = allocation.Lines
            .Where(line => line.GoalId.HasValue)
            .Select(line => line.GoalId!.Value)
            .Distinct();
        var investmentIds = allocation.Lines
            .Where(line => line.InvestmentId.HasValue)
            .Select(line => line.InvestmentId!.Value)
            .Distinct();

        var goalNames = await goalRepository.GetNamesByIdsAsync(userId, goalIds, cancellationToken);
        var investmentNames = await investmentRepository.GetNamesByIdsAsync(userId, investmentIds, cancellationToken);
        return allocation.ToDto(goalNames, investmentNames);
    }
}
