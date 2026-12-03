using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Salary360.Application.Alerts.Interfaces;
using Salary360.Application.Common;
using Salary360.Infrastructure.Identity;

namespace Salary360.Infrastructure.Alerts;

public sealed class UserPermissionReader(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole<Guid>> roleManager) : IUserPermissionReader
{
    public async Task<bool> HasPermissionAsync(
        Guid userId, string permission, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return false;

        var roles = await userManager.GetRolesAsync(user);
        foreach (var roleName in roles)
        {
            var role = await roleManager.FindByNameAsync(roleName);
            if (role is null)
                continue;

            var claims = await roleManager.GetClaimsAsync(role);
            if (claims.Any(claim =>
                    claim.Type == AppPermissions.ClaimType
                    && string.Equals(claim.Value, permission, StringComparison.Ordinal)))
                return true;
        }

        return false;
    }
}