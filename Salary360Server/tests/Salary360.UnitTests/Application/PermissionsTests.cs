using Salary360.Application.Common;

namespace Salary360.UnitTests.Application;

public sealed class PermissionsTests
{
    [Fact]
    public void Admin_HasEveryPermission()
        => Assert.Equal(AppPermissions.All, AppPermissions.ByRole[AppRoles.Admin]);

    [Fact]
    public void User_HasProfileAndSalaryPermissions()
        => Assert.Equal(
            [
                AppPermissions.Profile.View, AppPermissions.Profile.Update,
                AppPermissions.Salaries.View, AppPermissions.Salaries.Create,
                AppPermissions.Salaries.Update, AppPermissions.Salaries.Delete,
                AppPermissions.Expenses.View, AppPermissions.Expenses.Create,
                AppPermissions.Expenses.Update, AppPermissions.Expenses.Delete,
                AppPermissions.Allocations.View, AppPermissions.Allocations.Create,
                AppPermissions.Allocations.Update, AppPermissions.Allocations.Delete,
                AppPermissions.Goals.View, AppPermissions.Goals.Create,
                AppPermissions.Goals.Update, AppPermissions.Goals.Delete,
                AppPermissions.Financing.View, AppPermissions.Financing.Create,
                AppPermissions.Financing.Update, AppPermissions.Financing.Delete,
                AppPermissions.Investments.View, AppPermissions.Investments.Create,
                AppPermissions.Investments.Update, AppPermissions.Investments.Delete,
                AppPermissions.Alerts.View, AppPermissions.Alerts.Update,
                AppPermissions.FinancialProfile.View, AppPermissions.FinancialProfile.Update
            ],
            AppPermissions.ByRole[AppRoles.User]);

    [Fact]
    public void Permissions_AreUnique()
        => Assert.Equal(AppPermissions.All.Count, AppPermissions.All.Distinct().Count());
}
