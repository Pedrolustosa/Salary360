using Salary360.Application.Allocations.Dtos;
using Salary360.Application.Allocations.Interfaces;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Allocations.Queries;

public sealed class GetAllocationQueryHandler(
    IAllocationCompetenceReader reader,
    ICurrentUser currentUser) : IQueryHandler<GetAllocationQuery, SalaryAllocationDto?>
{
    public Task<SalaryAllocationDto?> HandleAsync(
        GetAllocationQuery request, CancellationToken cancellationToken = default)
        => reader.GetByCompetenceAsync(currentUser.GetUserId(), request.Year, request.Month, cancellationToken);
}
