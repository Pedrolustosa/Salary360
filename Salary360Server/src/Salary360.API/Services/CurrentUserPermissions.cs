using System.Security.Claims;
using Salary360.Application.Common;
using Salary360.Application.Interfaces.Identity;

namespace Salary360.API.Services;

public sealed class CurrentUserPermissions(IHttpContextAccessor httpContextAccessor) : ICurrentUserPermissions
{
    public bool HasPermission(string permission)
    {
        var principal = httpContextAccessor.HttpContext?.User;
        if (principal?.Identity?.IsAuthenticated != true)
            return false;

        return principal.Claims.Any(claim =>
            claim.Type == AppPermissions.ClaimType
            && string.Equals(claim.Value, permission, StringComparison.Ordinal));
    }
}