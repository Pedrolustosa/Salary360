using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Salary360.IntegrationTests.Support;

namespace Salary360.IntegrationTests;

public sealed class InvestmentFlowTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory factory;

    public InvestmentFlowTests(ApiFactory factory) => this.factory = factory;

    [Fact]
    public async Task Investments_FullFlow_AllocationLink_Isolation_AndAuth()
    {
        var client = factory.CreateClient();
        var userToken = await client.LoginAsync(ApiFactory.UserEmail, ApiFactory.UserPassword);
        var adminToken = await client.LoginAsync(ApiFactory.AdminEmail, ApiFactory.AdminPassword);
        var user = factory.CreateClient().WithToken(userToken);
        var admin = factory.CreateClient().WithToken(adminToken);
        var anonymous = factory.CreateClient();

        var unauthorized = await anonymous.GetAsync("/api/investments");
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);

        var create = await user.PostAsJsonAsync("/api/investments", new
        {
            name = $"CDB-{Guid.NewGuid():N}"[..20],
            type = "FixedIncome",
            institution = "Bank",
            colorKey = "Green",
            iconKey = "Banknotes",
            notes = (string?)null
        });
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var investment = await create.ReadJsonAsync();
        var investmentId = investment.GetProperty("id").GetGuid();

        var now = DateTime.UtcNow;
        var contribute = await user.PostAsJsonAsync($"/api/investments/{investmentId}/movements", new
        {
            kind = "Contribution",
            amount = 1000m,
            year = now.Year,
            month = now.Month,
            note = "Seed"
        });
        Assert.Equal(HttpStatusCode.Created, contribute.StatusCode);

        var value = await user.PutAsJsonAsync($"/api/investments/{investmentId}/valuations", new
        {
            year = now.Year,
            month = now.Month,
            marketValue = 1100m
        });
        Assert.Equal(HttpStatusCode.OK, value.StatusCode);

        var withdraw = await user.PostAsJsonAsync($"/api/investments/{investmentId}/movements", new
        {
            kind = "Withdrawal",
            amount = 100m,
            year = now.Year,
            month = now.Month,
            note = (string?)null
        });
        Assert.Equal(HttpStatusCode.Created, withdraw.StatusCode);

        var detail = await user.GetAsync($"/api/investments/{investmentId}");
        Assert.Equal(HttpStatusCode.OK, detail.StatusCode);
        var detailBody = await detail.ReadJsonAsync();
        Assert.True(detailBody.GetProperty("series").GetArrayLength() >= 1);

        var series = await user.GetAsync(
            $"/api/investments/series?fromYear={now.Year}&fromMonth={now.Month}&toYear={now.Year}&toMonth={now.Month}");
        Assert.Equal(HttpStatusCode.OK, series.StatusCode);

        var overview = await user.GetAsync("/api/investments/overview");
        Assert.Equal(HttpStatusCode.OK, overview.StatusCode);
        var overviewBody = await overview.ReadJsonAsync();
        Assert.False(overviewBody.GetProperty("inflationAvailable").GetBoolean());
        Assert.Equal(JsonValueKind.Null, overviewBody.GetProperty("realReturnPercent").ValueKind);

        var projection = await user.GetAsync(
            $"/api/investments/projection?investmentId={investmentId}&monthlyContribution=100&annualRatePercent=12&horizonMonths=12");
        Assert.Equal(HttpStatusCode.OK, projection.StatusCode);
        var projectionBody = await projection.ReadJsonAsync();
        Assert.Equal(3, projectionBody.GetProperty("scenarios").GetArrayLength());
        var rates = projectionBody.GetProperty("scenarios").EnumerateArray()
            .Select(scenario => scenario.GetProperty("annualRatePercent").GetDecimal())
            .OrderBy(rate => rate)
            .ToArray();
        Assert.Equal([10m, 12m, 14m], rates);
        Assert.True(projectionBody.GetProperty("series").GetArrayLength() >= 1);

        var saveAllocation = await user.PutAsJsonAsync("/api/allocations", new
        {
            year = now.Year,
            month = now.Month,
            lines = new object[]
            {
                new
                {
                    name = "CDB line",
                    type = "Investment",
                    amount = 1200m,
                    goalId = (Guid?)null,
                    investmentId = (Guid?)investmentId
                }
            }
        });
        Assert.Equal(HttpStatusCode.OK, saveAllocation.StatusCode);

        var listAfterLink = await user.GetAsync("/api/investments?status=Active&page=1&pageSize=20");
        Assert.Equal(HttpStatusCode.OK, listAfterLink.StatusCode);
        var listed = (await listAfterLink.ReadJsonAsync()).GetProperty("items").EnumerateArray()
            .First(item => item.GetProperty("id").GetGuid() == investmentId);
        Assert.Equal(1200m, listed.GetProperty("plannedThisMonth").GetDecimal());
        Assert.True(listed.GetProperty("pendingThisMonth").GetDecimal() > 0m);

        var saveWithoutInvestmentId = await user.PutAsJsonAsync("/api/allocations", new
        {
            year = now.Year,
            month = now.Month,
            lines = new object[]
            {
                new
                {
                    name = "Free ETF",
                    type = "Investment",
                    amount = 100m,
                    goalId = (Guid?)null,
                    investmentId = (Guid?)null
                }
            }
        });
        Assert.Equal(HttpStatusCode.OK, saveWithoutInvestmentId.StatusCode);

        var relink = await user.PutAsJsonAsync("/api/allocations", new
        {
            year = now.Year,
            month = now.Month,
            lines = new object[]
            {
                new
                {
                    name = "CDB line",
                    type = "Investment",
                    amount = 500m,
                    goalId = (Guid?)null,
                    investmentId = (Guid?)investmentId
                }
            }
        });
        Assert.Equal(HttpStatusCode.OK, relink.StatusCode);

        var archive = await user.PatchAsJsonAsync($"/api/investments/{investmentId}/archived", new { isArchived = true });
        Assert.Equal(HttpStatusCode.OK, archive.StatusCode);

        var archivedMovement = await user.PostAsJsonAsync($"/api/investments/{investmentId}/movements", new
        {
            kind = "Contribution",
            amount = 10m,
            year = now.Year,
            month = now.Month,
            note = (string?)null
        });
        Assert.Equal(HttpStatusCode.Conflict, archivedMovement.StatusCode);
        Assert.Equal("investment_archived", (await archivedMovement.ReadJsonAsync()).GetProperty("code").GetString());

        await user.PatchAsJsonAsync($"/api/investments/{investmentId}/archived", new { isArchived = false });

        var insufficient = await user.PostAsJsonAsync($"/api/investments/{investmentId}/movements", new
        {
            kind = "Withdrawal",
            amount = 999999m,
            year = now.Year,
            month = now.Month,
            note = (string?)null
        });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, insufficient.StatusCode);
        Assert.Equal("insufficient_balance", (await insufficient.ReadJsonAsync()).GetProperty("code").GetString());

        var adminGet = await admin.GetAsync($"/api/investments/{investmentId}");
        Assert.Equal(HttpStatusCode.NotFound, adminGet.StatusCode);

        var adminLink = await admin.PutAsJsonAsync("/api/allocations", new
        {
            year = now.Year,
            month = now.Month,
            lines = new object[]
            {
                new
                {
                    name = "Other user",
                    type = "Investment",
                    amount = 100m,
                    goalId = (Guid?)null,
                    investmentId = (Guid?)investmentId
                }
            }
        });
        Assert.Equal(HttpStatusCode.NotFound, adminLink.StatusCode);

        var delete = await user.DeleteAsync($"/api/investments/{investmentId}");
        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);
        Assert.True((await delete.ReadJsonAsync()).GetProperty("unlinkedAllocationLines").GetInt32() >= 1);

        var invalidPayload = await user.PostAsJsonAsync("/api/investments", new
        {
            name = "",
            type = "FixedIncome",
            institution = new string('i', 101),
            colorKey = "Green",
            iconKey = "Banknotes",
            notes = new string('n', 501)
        });
        Assert.Equal(HttpStatusCode.BadRequest, invalidPayload.StatusCode);
        Assert.True((await invalidPayload.ReadJsonAsync()).TryGetProperty("errors", out _));
    }

    [Fact]
    public async Task UnauthorizedAndForbidden()
    {
        var anonymous = factory.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync("/api/investments")).StatusCode);

        var adminToken = await factory.CreateClient().LoginAsync(ApiFactory.AdminEmail, ApiFactory.AdminPassword);
        var admin = factory.CreateClient().WithToken(adminToken);

        var strip = await admin.PutAsJsonAsync("/api/roles/User/permissions", new
        {
            permissions = new[] { "Profile.View", "Profile.Update" }
        });
        Assert.Equal(HttpStatusCode.OK, strip.StatusCode);

        var userToken = await factory.CreateClient().LoginAsync(ApiFactory.UserEmail, ApiFactory.UserPassword);
        var forbidden = await factory.CreateClient().WithToken(userToken).GetAsync("/api/investments");
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);

        var restore = await admin.PutAsJsonAsync("/api/roles/User/permissions", new
        {
            permissions = new[]
            {
                "Profile.View", "Profile.Update",
                "Salaries.View", "Salaries.Create", "Salaries.Update", "Salaries.Delete",
                "Expenses.View", "Expenses.Create", "Expenses.Update", "Expenses.Delete",
                "Allocations.View", "Allocations.Create", "Allocations.Update", "Allocations.Delete",
                "Goals.View", "Goals.Create", "Goals.Update", "Goals.Delete",
                "Investments.View", "Investments.Create", "Investments.Update", "Investments.Delete",
                "Financing.View", "Financing.Create", "Financing.Update", "Financing.Delete"
            }
        });
        Assert.Equal(HttpStatusCode.OK, restore.StatusCode);
    }
}
