using Salary360.Application.Common;
using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;

namespace Salary360.Application.Dashboard.Queries;

public sealed class GetDashboardAvailabilityQueryHandler(
    ISalaryRecordRepository salaryRepository,
    ICurrentUser currentUser,
    ICurrentUserPermissions permissions) : IQueryHandler<GetDashboardAvailabilityQuery, DashboardAvailabilityDto>
{
    public async Task<DashboardAvailabilityDto> HandleAsync(
        GetDashboardAvailabilityQuery request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var salary = await salaryRepository.GetByCompetenceAsync(userId, request.Year, request.Month, cancellationToken);
        return new DashboardAvailabilityDto(
            permissions.HasPermission(AppPermissions.Salaries.View),
            permissions.HasPermission(AppPermissions.Expenses.View),
            permissions.HasPermission(AppPermissions.Allocations.View),
            permissions.HasPermission(AppPermissions.Goals.View),
            permissions.HasPermission(AppPermissions.Financing.View),
            permissions.HasPermission(AppPermissions.Investments.View),
            salary is not null);
    }
}