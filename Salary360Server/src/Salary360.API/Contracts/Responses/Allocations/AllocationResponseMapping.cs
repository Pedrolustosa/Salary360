using Salary360.Application.Allocations.Dtos;

namespace Salary360.API.Contracts.Responses.Allocations;

public static class AllocationResponseMapping
{
    public static SalaryAllocationResponse ToResponse(this SalaryAllocationDto dto)
        => new(
            dto.Id,
            dto.Year,
            dto.Month,
            dto.TotalReserve,
            dto.TotalInvestment,
            dto.TotalAllocated,
            dto.Lines.Select(line => new AllocationLineResponse(
                line.Id,
                line.Name,
                line.Type,
                line.Amount,
                line.Order,
                line.GoalId,
                line.GoalName,
                line.InvestmentId,
                line.InvestmentName)).ToList(),
            dto.CreatedAtUtc,
            dto.UpdatedAtUtc);

    public static CopyAllocationResponse ToResponse(this CopyAllocationResultDto dto)
        => new(dto.CopiedLines, dto.DroppedGoalLinks);
}
