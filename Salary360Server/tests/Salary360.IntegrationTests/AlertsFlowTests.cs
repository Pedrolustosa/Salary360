using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;
using Salary360.Infrastructure.Persistence;
using Salary360.IntegrationTests.Support;

namespace Salary360.IntegrationTests;

public sealed class AlertsFlowTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly string[] UserPermissions =
    [
        "Profile.View", "Profile.Update",
        "Salaries.View", "Salaries.Create", "Salaries.Update", "Salaries.Delete",
        "Expenses.View", "Expenses.Create", "Expenses.Update", "Expenses.Delete",
        "Allocations.View", "Allocations.Create", "Allocations.Update", "Allocations.Delete",
        "Goals.View", "Goals.Create", "Goals.Update", "Goals.Delete",
        "Financing.View", "Financing.Create", "Financing.Update", "Financing.Delete",
        "Investments.View", "Investments.Create", "Investments.Update", "Investments.Delete",
        "Alerts.View", "Alerts.Update"
    ];

    [Fact]
    public async Task Summary_WithoutToken_Returns401()
    {
        var response = await factory.CreateClient().GetAsync("/api/alerts/summary");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ListSummaryAndPreferences_Return200_ForTheOwner()
    {
        var user = await UserClientAsync();
        var summary = await user.GetAsync("/api/alerts/summary");
        var list = await user.GetAsync("/api/alerts?status=Active&page=1&pageSize=20");
        var preferences = await user.GetAsync("/api/alerts/preferences");

        Assert.Equal(HttpStatusCode.OK, summary.StatusCode);
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(HttpStatusCode.OK, preferences.StatusCode);
        Assert.False((await preferences.ReadJsonAsync()).GetProperty("emailEnabled").GetBoolean());
    }

    [Fact]
    public async Task SavePreferences_RejectsLeadDays()
    {
        var user = await UserClientAsync();
        var response = await user.PutAsJsonAsync("/api/alerts/preferences", new
        {
            inAppEnabled = true,
            emailEnabled = false,
            minimumEmailSeverity = "Warning",
            enabledCategories = "All",
            dueReminderLeadDays = 0,
            language = "pt-BR"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("validation_failed", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Dismiss_OtherUsersAlert_Returns404_AndOwnerCanDismiss()
    {
        var ownerClient = factory.CreateClient();
        var (ownerId, ownerToken) = await ownerClient.RegisterAndConfirmAsync(factory, $"alerts-owner-{Guid.NewGuid():N}@example.com");
        ownerClient.WithToken(ownerToken);

        var other = factory.CreateClient();
        other.WithToken((await other.RegisterAndConfirmAsync(factory, $"alerts-other-{Guid.NewGuid():N}@example.com")).Token);

        var alertId = await InsertAlertAsync(ownerId, "isolation:expenses");

        var forbidden = await other.PostAsync($"/api/alerts/{alertId}/dismiss", null);
        Assert.Equal(HttpStatusCode.NotFound, forbidden.StatusCode);
        Assert.Equal("alert_not_found", (await forbidden.ReadJsonAsync()).GetProperty("code").GetString());

        var dismissed = await ownerClient.PostAsync($"/api/alerts/{alertId}/dismiss", null);
        Assert.Equal(HttpStatusCode.OK, dismissed.StatusCode);
        Assert.Equal("Dismissed", (await dismissed.ReadJsonAsync()).GetProperty("status").GetString());
    }

    [Fact]
    public async Task Snooze_InvalidDays_Returns400()
    {
        var client = factory.CreateClient();
        var (userId, token) = await client.RegisterAndConfirmAsync(factory, $"alerts-snooze-{Guid.NewGuid():N}@example.com");
        client.WithToken(token);
        var alertId = await InsertAlertAsync(userId, "snooze:expenses");

        var response = await client.PostAsJsonAsync($"/api/alerts/{alertId}/snooze", new { days = 2 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Evaluate_SecondCall_Returns429WithRetryAfter()
    {
        var client = factory.CreateClient();
        client.WithToken((await client.RegisterAndConfirmAsync(factory, $"alerts-eval-{Guid.NewGuid():N}@example.com")).Token);

        var first = await client.PostAsync("/api/alerts/evaluate", null);
        var second = await client.PostAsync("/api/alerts/evaluate", null);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, second.StatusCode);
        var problem = await second.ReadJsonAsync();
        Assert.Equal("evaluate_too_soon", problem.GetProperty("code").GetString());
        Assert.True(problem.GetProperty("retryAfterSeconds").GetInt32() > 0);
    }

    [Fact]
    public async Task WithoutAlertsPermission_Returns403()
    {
        var admin = factory.CreateClient();
        admin.WithToken(await admin.LoginAsync(ApiFactory.AdminEmail, ApiFactory.AdminPassword));
        var user = factory.CreateClient();
        user.WithToken(await user.LoginAsync(ApiFactory.UserEmail, ApiFactory.UserPassword));

        try
        {
            var stripped = UserPermissions.Where(permission => !permission.StartsWith("Alerts.", StringComparison.Ordinal)).ToArray();
            var update = await admin.PutAsJsonAsync("/api/roles/User/permissions", new { permissions = stripped });
            Assert.Equal(HttpStatusCode.OK, update.StatusCode);

            user.WithToken(await factory.CreateClient().LoginAsync(ApiFactory.UserEmail, ApiFactory.UserPassword));
            var response = await user.GetAsync("/api/alerts");
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
        finally
        {
            await admin.PutAsJsonAsync("/api/roles/User/permissions", new { permissions = UserPermissions });
        }
    }

    [Fact]
    public async Task DashboardAttention_StillReturns200()
    {
        var user = await UserClientAsync();
        var response = await user.GetAsync("/api/dashboard/attention?year=2026&month=12");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Retention_DeletesOnlyOldClosedAlerts()
    {
        var userId = Guid.NewGuid();
        var now = DateTime.UtcNow;
        var oldResolved = CreateClosed(userId, "old-resolved", now.AddDays(-120), resolved: true);
        var recentResolved = CreateClosed(userId, "recent-resolved", now.AddDays(-2), resolved: true);
        var oldDismissed = CreateClosed(userId, "old-dismissed", now.AddDays(-100), resolved: false);
        var active = UserAlert.Create(userId, "expenses_overdue", AlertCategory.Expenses, AlertSeverity.Warning, "still-active", "{}", 2026, 12, now.AddDays(-200));

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.UserAlerts.AddRange(oldResolved, recentResolved, oldDismissed, active);
            await db.SaveChangesAsync();
        }

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var repository = scope.ServiceProvider.GetRequiredService<IUserAlertRepository>();
            var deleted = await repository.DeleteOldClosedAsync(now.AddDays(-90));
            Assert.Equal(2, deleted);
        }

        await using var check = factory.Services.CreateAsyncScope();
        var remaining = await check.ServiceProvider.GetRequiredService<AppDbContext>().UserAlerts
            .Where(alert => alert.UserId == userId)
            .Select(alert => alert.ReferenceKey)
            .ToListAsync();
        Assert.Equal(["recent-resolved", "still-active"], remaining.OrderBy(key => key).ToArray());
    }

    private async Task<HttpClient> UserClientAsync()
    {
        var client = factory.CreateClient();
        return client.WithToken(await client.LoginAsync(ApiFactory.UserEmail, ApiFactory.UserPassword));
    }

    private async Task<Guid> InsertAlertAsync(Guid userId, string referenceKey)
    {
        var alert = UserAlert.Create(
            userId, "expenses_overdue", AlertCategory.Expenses, AlertSeverity.Warning,
            referenceKey, "{}", 2026, 12, DateTime.UtcNow);
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.UserAlerts.Add(alert);
        await db.SaveChangesAsync();
        return alert.Id;
    }

    private static UserAlert CreateClosed(Guid userId, string referenceKey, DateTime closedAt, bool resolved)
    {
        var alert = UserAlert.Create(
            userId, "goal_behind", AlertCategory.Goals, AlertSeverity.Warning,
            referenceKey, "{}", 2026, 12, closedAt.AddDays(-1));
        if (resolved)
            alert.Resolve(closedAt);
        else
            alert.Dismiss(closedAt);
        return alert;
    }
}
