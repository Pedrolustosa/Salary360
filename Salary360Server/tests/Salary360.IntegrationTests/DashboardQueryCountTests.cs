using System.Net;
using Salary360.IntegrationTests.Support;

namespace Salary360.IntegrationTests;

public sealed class DashboardQueryCountTests : IClassFixture<DashboardQueryCountApiFactory>
{
    private const int DashboardSummaryQueryCeiling = 25;

    private readonly DashboardQueryCountApiFactory factory;

    public DashboardQueryCountTests(DashboardQueryCountApiFactory factory) => this.factory = factory;

    [Fact]
    public async Task Summary_Endpoint_QueryCount_StaysWithinCeiling()
    {
        var client = factory.CreateClient();
        var token = await client.LoginAsync(ApiFactory.UserEmail, ApiFactory.UserPassword);
        var user = factory.CreateClient().WithToken(token);

        factory.CommandCounter.Reset();

        var response = await user.GetAsync("/api/dashboard/summary?year=2024&month=1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(
            factory.CommandCounter.Count <= DashboardSummaryQueryCeiling,
            $"Expected at most {DashboardSummaryQueryCeiling} EF commands, got {factory.CommandCounter.Count}.");
    }
}