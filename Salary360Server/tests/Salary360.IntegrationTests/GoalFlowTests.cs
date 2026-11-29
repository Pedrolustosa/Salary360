using System.Net;
using System.Net.Http.Json;
using Salary360.IntegrationTests.Support;

namespace Salary360.IntegrationTests;

public sealed class GoalFlowTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory factory;

    public GoalFlowTests(ApiFactory factory) => this.factory = factory;

    [Fact]
    public async Task Goals_CreateContributeDetailArchiveDelete_AndAllocationLink()
    {
        var client = factory.CreateClient();
        var userToken = await client.LoginAsync(ApiFactory.UserEmail, ApiFactory.UserPassword);
        var adminToken = await client.LoginAsync(ApiFactory.AdminEmail, ApiFactory.AdminPassword);
        var user = factory.CreateClient().WithToken(userToken);
        var admin = factory.CreateClient().WithToken(adminToken);
        var anonymous = factory.CreateClient();

        var unauthorized = await anonymous.GetAsync("/api/goals");
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);

        var create = await user.PostAsJsonAsync("/api/goals", new
        {
            name = $"Emergency-{Guid.NewGuid():N}"[..20],
            type = "EmergencyFund",
            targetAmount = 5000m,
            initialAmount = 500m,
            deadlineYear = DateTime.UtcNow.Year + 1,
            deadlineMonth = 12,
            colorKey = "Green",
            iconKey = "Banknotes",
            notes = (string?)null
        });
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var goal = await create.ReadJsonAsync();
        var goalId = goal.GetProperty("id").GetGuid();
        Assert.Equal(500m, goal.GetProperty("savedAmount").GetDecimal());

        var now = DateTime.UtcNow;
        var deposit = await user.PostAsJsonAsync($"/api/goals/{goalId}/contributions", new
        {
            kind = "Deposit",
            amount = 300m,
            year = now.Year,
            month = now.Month,
            note = "First"
        });
        Assert.Equal(HttpStatusCode.Created, deposit.StatusCode);

        var withdrawalTooMuch = await user.PostAsJsonAsync($"/api/goals/{goalId}/contributions", new
        {
            kind = "Withdrawal",
            amount = 900m,
            year = now.Year,
            month = now.Month,
            note = (string?)null
        });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, withdrawalTooMuch.StatusCode);
        Assert.Equal("insufficient_saved", (await withdrawalTooMuch.ReadJsonAsync()).GetProperty("code").GetString());

        var detail = await user.GetAsync($"/api/goals/{goalId}");
        Assert.Equal(HttpStatusCode.OK, detail.StatusCode);
        var detailBody = await detail.ReadJsonAsync();
        Assert.Equal(800m, detailBody.GetProperty("savedAmount").GetDecimal());
        Assert.True(detailBody.GetProperty("series").GetArrayLength() >= 1);

        var saveAllocation = await user.PutAsJsonAsync("/api/allocations", new
        {
            year = now.Year,
            month = now.Month,
            lines = new object[]
            {
                new { name = "Reserve", type = "Reserve", amount = 400m, goalId = (Guid?)goalId, investmentId = (Guid?)null },
                new { name = "ETF", type = "Investment", amount = 200m, goalId = (Guid?)null, investmentId = (Guid?)null }
            }
        });
        Assert.Equal(HttpStatusCode.OK, saveAllocation.StatusCode);

        var investmentLink = await user.PutAsJsonAsync("/api/allocations", new
        {
            year = now.Year,
            month = now.Month,
            lines = new object[]
            {
                new { name = "ETF", type = "Investment", amount = 200m, goalId = (Guid?)goalId, investmentId = (Guid?)null }
            }
        });
        Assert.Equal(HttpStatusCode.BadRequest, investmentLink.StatusCode);

        var listAfterLink = await user.GetAsync("/api/goals?status=Active&page=1&pageSize=20");
        Assert.Equal(HttpStatusCode.OK, listAfterLink.StatusCode);

        var saveWithoutGoal = await user.PutAsJsonAsync("/api/allocations", new
        {
            year = now.Year,
            month = now.Month,
            lines = new object[]
            {
                new { name = "Free reserve", type = "Reserve", amount = 100m, goalId = (Guid?)null, investmentId = (Guid?)null }
            }
        });
        Assert.Equal(HttpStatusCode.OK, saveWithoutGoal.StatusCode);

        var archive = await user.PatchAsJsonAsync($"/api/goals/{goalId}/archived", new { isArchived = true });
        Assert.Equal(HttpStatusCode.OK, archive.StatusCode);

        var archivedContribution = await user.PostAsJsonAsync($"/api/goals/{goalId}/contributions", new
        {
            kind = "Deposit",
            amount = 10m,
            year = now.Year,
            month = now.Month,
            note = (string?)null
        });
        Assert.Equal(HttpStatusCode.Conflict, archivedContribution.StatusCode);
        Assert.Equal("goal_archived", (await archivedContribution.ReadJsonAsync()).GetProperty("code").GetString());

        await user.PatchAsJsonAsync($"/api/goals/{goalId}/archived", new { isArchived = false });

        var adminGet = await admin.GetAsync($"/api/goals/{goalId}");
        Assert.Equal(HttpStatusCode.NotFound, adminGet.StatusCode);

        var relink = await user.PutAsJsonAsync("/api/allocations", new
        {
            year = now.Year,
            month = now.Month,
            lines = new object[]
            {
                new { name = "Reserve", type = "Reserve", amount = 250m, goalId = (Guid?)goalId, investmentId = (Guid?)null }
            }
        });
        Assert.Equal(HttpStatusCode.OK, relink.StatusCode);

        var delete = await user.DeleteAsync($"/api/goals/{goalId}");
        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);
        var deleteBody = await delete.ReadJsonAsync();
        Assert.True(deleteBody.GetProperty("unlinkedAllocationLines").GetInt32() >= 1);

        var invalidPayload = await user.PostAsJsonAsync("/api/goals", new
        {
            name = "",
            type = "EmergencyFund",
            targetAmount = 0m,
            initialAmount = -1m,
            deadlineYear = 1800,
            deadlineMonth = 13,
            colorKey = "Green",
            iconKey = "Banknotes",
            notes = new string('n', 501)
        });
        Assert.Equal(HttpStatusCode.BadRequest, invalidPayload.StatusCode);
        Assert.True((await invalidPayload.ReadJsonAsync()).TryGetProperty("errors", out _));
    }
}
