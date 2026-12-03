namespace Salary360.Application.Common;

public static class AppPermissions
{
    public const string ClaimType = "permission";

    public static class Profile
    {
        public const string View = "Profile.View";
        public const string Update = "Profile.Update";
    }

    public static class Users
    {
        public const string View = "Users.View";
        public const string Create = "Users.Create";
        public const string Update = "Users.Update";
        public const string Delete = "Users.Delete";
    }

    public static class Roles
    {
        public const string View = "Roles.View";
        public const string Create = "Roles.Create";
        public const string Update = "Roles.Update";
        public const string Delete = "Roles.Delete";
    }

    public static class Salaries
    {
        public const string View = "Salaries.View";
        public const string Create = "Salaries.Create";
        public const string Update = "Salaries.Update";
        public const string Delete = "Salaries.Delete";
    }

    public static class Expenses
    {
        public const string View = "Expenses.View";
        public const string Create = "Expenses.Create";
        public const string Update = "Expenses.Update";
        public const string Delete = "Expenses.Delete";
    }

    public static class Allocations
    {
        public const string View = "Allocations.View";
        public const string Create = "Allocations.Create";
        public const string Update = "Allocations.Update";
        public const string Delete = "Allocations.Delete";
    }

    public static class Goals
    {
        public const string View = "Goals.View";
        public const string Create = "Goals.Create";
        public const string Update = "Goals.Update";
        public const string Delete = "Goals.Delete";
    }

    public static class Financing
    {
        public const string View = "Financing.View";
        public const string Create = "Financing.Create";
        public const string Update = "Financing.Update";
        public const string Delete = "Financing.Delete";
    }

    public static class Investments
    {
        public const string View = "Investments.View";
        public const string Create = "Investments.Create";
        public const string Update = "Investments.Update";
        public const string Delete = "Investments.Delete";
    }

    public static class Alerts
    {
        public const string View = "Alerts.View";
        public const string Update = "Alerts.Update";
    }

    public static class FinancialProfile
    {
        public const string View = "FinancialProfile.View";
        public const string Update = "FinancialProfile.Update";
    }

    public static IReadOnlyList<string> All { get; } =
    [
        Profile.View, Profile.Update,
        Users.View, Users.Create, Users.Update, Users.Delete,
        Roles.View, Roles.Create, Roles.Update, Roles.Delete,
        Salaries.View, Salaries.Create, Salaries.Update, Salaries.Delete,
        Expenses.View, Expenses.Create, Expenses.Update, Expenses.Delete,
        Allocations.View, Allocations.Create, Allocations.Update, Allocations.Delete,
        Goals.View, Goals.Create, Goals.Update, Goals.Delete,
        Financing.View, Financing.Create, Financing.Update, Financing.Delete,
        Investments.View, Investments.Create, Investments.Update, Investments.Delete,
        Alerts.View, Alerts.Update,
        FinancialProfile.View, FinancialProfile.Update
    ];

    private static readonly IReadOnlyList<string> UserPermissions =
    [
        Profile.View, Profile.Update,
        Salaries.View, Salaries.Create, Salaries.Update, Salaries.Delete,
        Expenses.View, Expenses.Create, Expenses.Update, Expenses.Delete,
        Allocations.View, Allocations.Create, Allocations.Update, Allocations.Delete,
        Goals.View, Goals.Create, Goals.Update, Goals.Delete,
        Financing.View, Financing.Create, Financing.Update, Financing.Delete,
        Investments.View, Investments.Create, Investments.Update, Investments.Delete,
        Alerts.View, Alerts.Update,
        FinancialProfile.View, FinancialProfile.Update
    ];

    public static IReadOnlyDictionary<string, IReadOnlyList<string>> ByRole { get; } =
        new Dictionary<string, IReadOnlyList<string>>
        {
            [AppRoles.Admin] = All,
            [AppRoles.User] = UserPermissions
        };
}
