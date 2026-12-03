namespace Salary360.Application.Dashboard.Attention;

public interface IAttentionPermissionGate
{
    bool Has(string permission);
}