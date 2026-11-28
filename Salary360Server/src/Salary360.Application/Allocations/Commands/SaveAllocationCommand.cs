using Salary360.Application.Allocations.Dtos;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Allocations.Commands;

public sealed record SaveAllocationCommand(
    int Year,
    int Month,
    IReadOnlyList<AllocationLineInputDto> Lines) : ICommand<SalaryAllocationDto>;
