using System.Net;
using System.Net.Http.Json;
using Salary360.IntegrationTests.Support;

namespace Salary360.IntegrationTests;

public sealed class FinancingFlowTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory factory;

    public FinancingFlowTests(ApiFactory factory) => this.factory = factory;

    [Fact]
    public async Task Simulate_StillWorks()
    {
        var client = factory.CreateClient();
        var token = await client.LoginAsync(ApiFactory.UserEmail, ApiFactory.UserPassword);
        var user = factory.CreateClient().WithToken(token);

        var response = await user.PostAsJsonAsync("/api/financing/simulate", new
        {
            assetType = "Property",
            assetValue = 100000m,
            downPayment = 20000m,
            termMonths = 12,
            systems = new[] { "Sac", "Price" },
            rateKind = "Monthly",
            ratePercent = 1m,
            insurancePercentPerMonth = 0m,
            monthlyFee = 0m
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.ReadJsonAsync();
        Assert.True(body.GetProperty("systems").GetArrayLength() >= 2);
    }

    [Fact]
    public async Task Plan_Proposals_Comparison_Contract_Schedule_Extras_Status_Cancel()
    {
        var client = factory.CreateClient();
        var userToken = await client.LoginAsync(ApiFactory.UserEmail, ApiFactory.UserPassword);
        var adminToken = await client.LoginAsync(ApiFactory.AdminEmail, ApiFactory.AdminPassword);
        var user = factory.CreateClient().WithToken(userToken);
        var admin = factory.CreateClient().WithToken(adminToken);
        var anonymous = factory.CreateClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync("/api/financing/plans")).StatusCode);

        var invalid = await user.PostAsJsonAsync("/api/financing/plans", new
        {
            name = "",
            assetType = "Property",
            assetValue = 0m,
            downPayment = -1m,
            termMonths = 0,
            downPaymentGoalId = (Guid?)null,
            notes = new string('n', 501)
        });
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        Assert.True((await invalid.ReadJsonAsync()).TryGetProperty("errors", out _));

        var create = await user.PostAsJsonAsync("/api/financing/plans", new
        {
            name = $"Plan-{Guid.NewGuid():N}"[..20],
            assetType = "Property",
            assetValue = 200000m,
            downPayment = 40000m,
            termMonths = 120,
            downPaymentGoalId = (Guid?)null,
            notes = (string?)null
        });
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var plan = await create.ReadJsonAsync();
        var planId = plan.GetProperty("id").GetGuid();

        var contractWithoutProposal = await user.PostAsJsonAsync($"/api/financing/plans/{planId}/contract", new
        {
            proposalId = Guid.NewGuid(),
            firstInstallmentYear = DateTime.UtcNow.Year,
            firstInstallmentMonth = DateTime.UtcNow.Month
        });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, contractWithoutProposal.StatusCode);
        Assert.Equal("proposal_required", (await contractWithoutProposal.ReadJsonAsync()).GetProperty("code").GetString());

        var proposalA = await user.PostAsJsonAsync($"/api/financing/plans/{planId}/proposals", new
        {
            institution = "Bank A",
            amortizationSystem = "Price",
            rateKind = "Monthly",
            ratePercent = 1.0m,
            insurancePercentPerMonth = 0m,
            monthlyFee = 10m,
            notes = (string?)null,
            costs = Array.Empty<object>()
        });
        Assert.Equal(HttpStatusCode.Created, proposalA.StatusCode);
        var proposalAId = (await proposalA.ReadJsonAsync()).GetProperty("id").GetGuid();

        var proposalB = await user.PostAsJsonAsync($"/api/financing/plans/{planId}/proposals", new
        {
            institution = "Bank B",
            amortizationSystem = "Sac",
            rateKind = "Monthly",
            ratePercent = 1.4m,
            insurancePercentPerMonth = 0m,
            monthlyFee = 15m,
            notes = (string?)null,
            costs = Array.Empty<object>()
        });
        Assert.Equal(HttpStatusCode.Created, proposalB.StatusCode);

        var comparison = await user.GetAsync($"/api/financing/plans/{planId}/comparison");
        Assert.Equal(HttpStatusCode.OK, comparison.StatusCode);
        Assert.True((await comparison.ReadJsonAsync()).GetProperty("rankings").GetArrayLength() >= 2);

        var funding = await user.GetAsync($"/api/financing/plans/{planId}/down-payment-funding");
        Assert.Equal(HttpStatusCode.OK, funding.StatusCode);

        var first = DateTime.UtcNow.AddMonths(-2);
        var contract = await user.PostAsJsonAsync($"/api/financing/plans/{planId}/contract", new
        {
            proposalId = proposalAId,
            firstInstallmentYear = first.Year,
            firstInstallmentMonth = first.Month
        });
        Assert.Equal(HttpStatusCode.OK, contract.StatusCode);
        Assert.Equal("Contracted", (await contract.ReadJsonAsync()).GetProperty("status").GetString());

        var addWhileContracted = await user.PostAsJsonAsync($"/api/financing/plans/{planId}/proposals", new
        {
            institution = "Bank C",
            amortizationSystem = "Price",
            rateKind = "Monthly",
            ratePercent = 1.1m,
            insurancePercentPerMonth = 0m,
            monthlyFee = 0m,
            notes = (string?)null,
            costs = Array.Empty<object>()
        });
        Assert.Equal(HttpStatusCode.Conflict, addWhileContracted.StatusCode);
        Assert.Equal("plan_contracted", (await addWhileContracted.ReadJsonAsync()).GetProperty("code").GetString());

        var schedule = await user.GetAsync($"/api/financing/plans/{planId}/schedule?page=1&pageSize=12");
        Assert.Equal(HttpStatusCode.OK, schedule.StatusCode);
        var scheduleBody = await schedule.ReadJsonAsync();
        Assert.True(scheduleBody.GetProperty("items").GetArrayLength() > 0);

        var extra = await user.PostAsJsonAsync($"/api/financing/plans/{planId}/extra-payments", new
        {
            year = first.Year,
            month = first.Month,
            amount = 500m,
            effect = "ReduceTerm"
        });
        Assert.Equal(HttpStatusCode.Created, extra.StatusCode);
        var extraId = (await extra.ReadJsonAsync()).GetProperty("id").GetGuid();

        var status = await user.GetAsync($"/api/financing/plans/{planId}/status");
        Assert.Equal(HttpStatusCode.OK, status.StatusCode);
        var statusBody = await status.ReadJsonAsync();
        Assert.True(statusBody.GetProperty("paidInstallments").GetInt32() >= 1);

        var sync1 = await user.PostAsJsonAsync($"/api/financing/plans/{planId}/sync-expenses", new { });
        Assert.Equal(HttpStatusCode.OK, sync1.StatusCode);
        var sync1Body = await sync1.ReadJsonAsync();
        Assert.True(sync1Body.GetProperty("created").GetInt32() > 0);

        var sync2 = await user.PostAsJsonAsync($"/api/financing/plans/{planId}/sync-expenses", new { });
        Assert.Equal(HttpStatusCode.OK, sync2.StatusCode);
        var sync2Body = await sync2.ReadJsonAsync();
        Assert.Equal(0, sync2Body.GetProperty("created").GetInt32());

        var overview = await user.GetAsync("/api/financing/overview");
        Assert.Equal(HttpStatusCode.OK, overview.StatusCode);

        await user.DeleteAsync($"/api/financing/plans/{planId}/extra-payments/{extraId}");

        var cancel = await user.DeleteAsync($"/api/financing/plans/{planId}/contract");
        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
        Assert.Equal("Planning", (await cancel.ReadJsonAsync()).GetProperty("status").GetString());

        var adminGet = await admin.GetAsync($"/api/financing/plans/{planId}");
        Assert.Equal(HttpStatusCode.NotFound, adminGet.StatusCode);

        var delete = await user.DeleteAsync($"/api/financing/plans/{planId}");
        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);
        Assert.True((await delete.ReadJsonAsync()).TryGetProperty("unlinkedExpenses", out _));
    }

    [Fact]
    public async Task Sync_IgnoresPastAndPaid_AndRespectsFutureLimit()
    {
        var client = factory.CreateClient();
        var token = await client.LoginAsync(ApiFactory.UserEmail, ApiFactory.UserPassword);
        var user = factory.CreateClient().WithToken(token);

        var create = await user.PostAsJsonAsync("/api/financing/plans", new
        {
            name = $"Sync-{Guid.NewGuid():N}"[..20],
            assetType = "Vehicle",
            assetValue = 50000m,
            downPayment = 10000m,
            termMonths = 36,
            downPaymentGoalId = (Guid?)null,
            notes = (string?)null
        });
        var planId = (await create.ReadJsonAsync()).GetProperty("id").GetGuid();

        var proposal = await user.PostAsJsonAsync($"/api/financing/plans/{planId}/proposals", new
        {
            institution = "Auto Bank",
            amortizationSystem = "Price",
            rateKind = "Monthly",
            ratePercent = 1.2m,
            insurancePercentPerMonth = 0m,
            monthlyFee = 0m,
            notes = (string?)null,
            costs = Array.Empty<object>()
        });
        var proposalId = (await proposal.ReadJsonAsync()).GetProperty("id").GetGuid();

        var first = DateTime.UtcNow.AddMonths(-1);
        await user.PostAsJsonAsync($"/api/financing/plans/{planId}/contract", new
        {
            proposalId,
            firstInstallmentYear = first.Year,
            firstInstallmentMonth = first.Month
        });

        var sync = await user.PostAsJsonAsync($"/api/financing/plans/{planId}/sync-expenses", new { });
        Assert.Equal(HttpStatusCode.OK, sync.StatusCode);
        var body = await sync.ReadJsonAsync();
        Assert.True(body.GetProperty("ignored").GetInt32() >= 1);
        Assert.True(body.GetProperty("created").GetInt32() <= 60);

        var expensesBefore = await user.GetAsync(
            $"/api/expenses?year={DateTime.UtcNow.Year}&month={DateTime.UtcNow.Month}&page=1&pageSize=50");
        Assert.Equal(HttpStatusCode.OK, expensesBefore.StatusCode);

        await user.DeleteAsync($"/api/financing/plans/{planId}");
    }

    [Fact]
    public async Task UnauthorizedAndForbidden()
    {
        var anonymous = factory.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync("/api/financing/plans")).StatusCode);

        var adminToken = await factory.CreateClient().LoginAsync(ApiFactory.AdminEmail, ApiFactory.AdminPassword);
        var admin = factory.CreateClient().WithToken(adminToken);

        var strip = await admin.PutAsJsonAsync("/api/roles/User/permissions", new
        {
            permissions = new[] { "Profile.View", "Profile.Update" }
        });
        Assert.Equal(HttpStatusCode.OK, strip.StatusCode);

        var userToken = await factory.CreateClient().LoginAsync(ApiFactory.UserEmail, ApiFactory.UserPassword);
        var forbidden = await factory.CreateClient().WithToken(userToken).GetAsync("/api/financing/plans");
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
