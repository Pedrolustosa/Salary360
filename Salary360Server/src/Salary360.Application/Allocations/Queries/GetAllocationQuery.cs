using Salary360.Application.Allocations.Dtos;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Allocations.Queries;

public sealed record GetAllocationQuery(int Year, int Month) : IQuery<SalaryAllocationDto?>;
