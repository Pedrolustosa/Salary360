using Salary360.Application.Dashboard.Attention;
using Salary360.Application.Interfaces.Identity;

namespace Salary360.API.Services;

public sealed class CurrentUserAttentionPermissionGate(ICurrentUserPermissions permissions) : IAttentionPermissionGate
{
    public bool Has(string permission) => permissions.HasPermission(permission);
}