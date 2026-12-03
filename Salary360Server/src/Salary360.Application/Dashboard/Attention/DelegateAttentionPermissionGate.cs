namespace Salary360.Application.Dashboard.Attention;

public sealed class DelegateAttentionPermissionGate(Func<string, bool> has) : IAttentionPermissionGate
{
    public bool Has(string permission) => has(permission);
}