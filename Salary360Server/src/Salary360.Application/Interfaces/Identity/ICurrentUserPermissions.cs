namespace Salary360.Application.Interfaces.Identity;

public interface ICurrentUserPermissions
{
    bool HasPermission(string permission);
}