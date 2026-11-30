using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Salary360.IntegrationTests.Support;

namespace Salary360.IntegrationTests;

public sealed class DashboardIntegrationTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory factory;

    public DashboardIntegrationTests(ApiFactory factory) => this.factory = factory;

    private static async Task RestoreUserPermissionsAsync(HttpClient admin)
    {
        var restore = await admin.PutAsJsonAsync("/api/roles/User/permissions", new
        {
            permissions = new[]
            {
                "Profile.View", "Profile.Update",
                "Salaries.View", "Salaries.Create", "Salaries.Update", "Salaries.Delete",
                "Expenses.View", "Expenses.Create", "Expenses.Update", "Expenses.Delete",
                "Allocations.View", "Allocations.Create", "Allocations.Update", "Allocations.Delete",
                "Goals.View", "Goals.Create", "Goals.Update", "Goals.Delete",
                "Financing.View", "Financing.Create", "Financing.Update", "Financing.Delete",
                "Investments.View", "Investments.Create", "Investments.Update", "Investments.Delete"
            }
        });
        Assert.Equal(HttpStatusCode.OK, restore.StatusCode);
    }

    [Fact]
    public async Task Endpoints_Return200_WithAuth_AndNoStoreCache()
    {
        var client = factory.CreateClient();
        var userToken = await client.LoginAsync(ApiFactory.UserEmail, ApiFactory.UserPassword);
        var user = factory.CreateClient().WithToken(userToken);

        const int year = 2022;
        const int month = 3;

        var salary = await user.PostAsJsonAsync("/api/salaries", new
        {
            year,
            month,
            grossAmount = 4000m,
            notes = (string?)null,
            items = new[] { new { name = "INSS", type = "Deduction", amount = 400m } }
        });
        Assert.Equal(HttpStatusCode.Created, salary.StatusCode);

        var category = await user.PostAsJsonAsync("/api/expense-categories", new
        {
            name = $"Dash-{Guid.NewGuid():N}"[..16],
            colorKey = "Blue",
            iconKey = "Home"
        });
        var categoryId = (await category.ReadJsonAsync()).GetProperty("id").GetGuid();

        await user.PostAsJsonAsync("/api/expenses", new
        {
            categoryId,
            name = "Rent",
            type = "Fixed",
            amount = 1200m,
            year,
            month,
            dueDay = 10,
            isPaid = true,
            notes = (string?)null,
            recurrence = "None",
            recurrenceCount = (int?)null
        });

        await user.PutAsJsonAsync("/api/allocations", new
        {
            year,
            month,
            lines = new[]
            {
                new { name = "Reserve", type = "Reserve", amount = 300m, goalId = (Guid?)null, investmentId = (Guid?)null }
            }
        });

        var endpoints = new[]
        {
            $"/api/dashboard/availability?year={year}&month={month}",
            $"/api/dashboard/summary?year={year}&month={month}",
            $"/api/dashboard/cash-flow?endYear={year}&endMonth={month}&months=6",
            $"/api/dashboard/expenses-by-category?year={year}&month={month}&top=5",
            "/api/dashboard/goals?limit=3",
            "/api/dashboard/financing",
            "/api/dashboard/investments",
            "/api/dashboard/upcoming?days=15",
            $"/api/dashboard/attention?year={year}&month={month}"
        };

        foreach (var path in endpoints)
        {
            var response = await user.GetAsync(path);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var cache = response.Headers.CacheControl;
            Assert.NotNull(cache);
            Assert.True(cache.NoStore);
            Assert.True(cache.Private);
        }

        var summary = await (await user.GetAsync($"/api/dashboard/summary?year={year}&month={month}")).ReadJsonAsync();
        Assert.True(summary.GetProperty("hasSalary").GetBoolean());
        Assert.Equal(3600m, summary.GetProperty("netAmount").GetDecimal());
    }

    [Fact]
    public async Task Unauthorized_Returns401()
    {
        var response = await factory.CreateClient().GetAsync("/api/dashboard/summary?year=2024&month=1");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Goals_Forbidden_WithoutPermission_AndHiddenFromAvailability()
    {
        var adminToken = await factory.CreateClient().LoginAsync(ApiFactory.AdminEmail, ApiFactory.AdminPassword);
        var admin = factory.CreateClient().WithToken(adminToken);

        var strip = await admin.PutAsJsonAsync("/api/roles/User/permissions", new
        {
            permissions = new[]
            {
                "Profile.View", "Profile.Update",
                "Salaries.View", "Salaries.Create", "Salaries.Update", "Salaries.Delete",
                "Expenses.View", "Expenses.Create", "Expenses.Update", "Expenses.Delete",
                "Allocations.View", "Allocations.Create", "Allocations.Update", "Allocations.Delete",
                "Financing.View", "Financing.Create", "Financing.Update", "Financing.Delete",
                "Investments.View", "Investments.Create", "Investments.Update", "Investments.Delete"
            }
        });
        Assert.Equal(HttpStatusCode.OK, strip.StatusCode);

        try
        {
            var userToken = await factory.CreateClient().LoginAsync(ApiFactory.UserEmail, ApiFactory.UserPassword);
            var user = factory.CreateClient().WithToken(userToken);

            Assert.Equal(HttpStatusCode.Forbidden, (await user.GetAsync("/api/dashboard/goals?limit=3")).StatusCode);

            var availability = await (await user.GetAsync("/api/dashboard/availability?year=2024&month=6")).ReadJsonAsync();
            Assert.False(availability.GetProperty("canViewGoals").GetBoolean());
        }
        finally
        {
            await RestoreUserPermissionsAsync(admin);
        }
    }

    [Fact]
    public async Task Isolation_UserNeverSeesOtherUsersData()
    {
        var client = factory.CreateClient();
        var userToken = await client.LoginAsync(ApiFactory.UserEmail, ApiFactory.UserPassword);
        var adminToken = await client.LoginAsync(ApiFactory.AdminEmail, ApiFactory.AdminPassword);
        var user = factory.CreateClient().WithToken(userToken);
        var admin = factory.CreateClient().WithToken(adminToken);

        const int year = 2020;
        const int month = 7;

        var create = await user.PostAsJsonAsync("/api/salaries", new
        {
            year,
            month,
            grossAmount = 2500m,
            notes = (string?)null,
            items = Array.Empty<object>()
        });
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);

        var foreignSummary = await admin.GetAsync($"/api/dashboard/summary?year={year}&month={month}");
        Assert.Equal(HttpStatusCode.OK, foreignSummary.StatusCode);
        Assert.False((await foreignSummary.ReadJsonAsync()).GetProperty("hasSalary").GetBoolean());
    }

    [Fact]
    public async Task MonthWithoutSalary_ReturnsHasSalaryFalse()
    {
        var userToken = await factory.CreateClient().LoginAsync(ApiFactory.UserEmail, ApiFactory.UserPassword);
        var user = factory.CreateClient().WithToken(userToken);

        var response = await user.GetAsync("/api/dashboard/summary?year=2019&month=1");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.ReadJsonAsync();
        Assert.False(body.GetProperty("hasSalary").GetBoolean());
        Assert.Equal(JsonValueKind.Null, body.GetProperty("netAmount").ValueKind);
        Assert.Equal(0m, body.GetProperty("expensesTotal").GetDecimal());
    }
}