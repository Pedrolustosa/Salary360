using Salary360.Application.Allocations.Dtos;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Allocations.Commands;

public sealed record CopyAllocationCommand(
    int FromYear,
    int FromMonth,
    int ToYear,
    int ToMonth) : ICommand<CopyAllocationResultDto>;
