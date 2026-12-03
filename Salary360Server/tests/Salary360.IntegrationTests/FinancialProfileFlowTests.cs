using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Salary360.Application.Common;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;
using Salary360.Infrastructure.Identity;
using Salary360.Infrastructure.Persistence;
using Salary360.IntegrationTests.Support;

namespace Salary360.IntegrationTests;

public sealed class FinancialProfileFlowTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory factory;

    public FinancialProfileFlowTests(ApiFactory factory)
    {
        this.factory = factory;
    }

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        var response = await factory.CreateClient().GetAsync("/api/profile");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Defaults_Upsert_Reset_AreIdempotent()
    {
        var user = await FreshUser();
        var defaults = await (await user.GetAsync("/api/profile")).ReadJsonAsync();
        Assert.True(defaults.GetProperty("isDefault").GetBoolean());
        Assert.Equal(6, defaults.GetProperty("emergencyReserveMonths").GetInt32());
        Assert.Equal(20m, defaults.GetProperty("targetSavingsRatePercent").GetDecimal());

        var saved = await user.PutAsJsonAsync("/api/profile", Body(AllocationModel.FiftyThirtyTwenty, null, null, null, Array.Empty<object>()));
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        var profile = await saved.ReadJsonAsync();
        Assert.False(profile.GetProperty("isDefault").GetBoolean());
        Assert.Equal(50m, profile.GetProperty("needsPercent").GetDecimal());
        Assert.Equal(30m, profile.GetProperty("wantsPercent").GetDecimal());
        Assert.Equal(20m, profile.GetProperty("futurePercent").GetDecimal());

        var again = await user.PutAsJsonAsync("/api/profile", Body(AllocationModel.Custom, 40m, 40m, 20m, Array.Empty<object>()));
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);

        var firstDelete = await user.DeleteAsync("/api/profile");
        var secondDelete = await user.DeleteAsync("/api/profile");
        Assert.Equal(HttpStatusCode.NoContent, firstDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, secondDelete.StatusCode);

        var restored = await (await user.GetAsync("/api/profile")).ReadJsonAsync();
        Assert.True(restored.GetProperty("isDefault").GetBoolean());
    }

    [Fact]
    public async Task InvalidSum_AndForeignCategory_Fail()
    {
        var user = await FreshUser();
        var invalid = await user.PutAsJsonAsync("/api/profile", Body(AllocationModel.Custom, 10m, 10m, 10m, Array.Empty<object>()));
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        Assert.Equal("validation_failed", (await invalid.ReadJsonAsync()).GetProperty("code").GetString());

        var missing = await user.PutAsJsonAsync("/api/profile", Body(
            AllocationModel.FiftyThirtyTwenty,
            null,
            null,
            null,
            new[] { new { categoryId = Guid.NewGuid(), group = "Needs" } }));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("category_not_found", (await missing.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task WithoutUpdate_IsForbidden_AndOmittedIndicatorsStayOut()
    {
        await RemoveClaimAsync(AppRoles.User, AppPermissions.FinancialProfile.Update);
        var user = await FreshUser();
        var forbidden = await user.PutAsJsonAsync("/api/profile", Body(AllocationModel.FiftyThirtyTwenty, null, null, null, Array.Empty<object>()));
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);

        await RemoveClaimAsync(AppRoles.User, AppPermissions.Goals.View);
        await RemoveClaimAsync(AppRoles.User, AppPermissions.Expenses.View);
        user = await FreshUser();
        var indicators = await (await user.GetAsync("/api/profile/indicators")).ReadJsonAsync();
        Assert.Equal(JsonValueKind.Null, indicators.GetProperty("emergencyReserve").ValueKind);
        Assert.Contains(
            indicators.GetProperty("omittedIndicators").EnumerateArray().Select(item => item.GetString()),
            key => key == "emergencyReserve");
    }

    [Fact]
    public async Task UniqueIndex_Cascade_AndMigrationRoundTrip()
    {
        var client = factory.CreateClient();
        var (ownerId, _) = await client.RegisterAndConfirmAsync(factory, $"profile-db-{Guid.NewGuid():N}@example.com");
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var now = DateTime.UtcNow;
        db.FinancialProfiles.Add(FinancialProfile.Create(ownerId, 6, 20m, AllocationModel.FiftyThirtyTwenty, 0, 0, 0, 5, 12, null, false, 6, null, null, now));
        await db.SaveChangesAsync();

        db.ChangeTracker.Clear();
        db.FinancialProfiles.Add(FinancialProfile.Create(ownerId, 6, 20m, AllocationModel.FiftyThirtyTwenty, 0, 0, 0, 5, 12, null, false, 6, null, null, now));
        await Assert.ThrowsAnyAsync<DbUpdateException>(() => db.SaveChangesAsync());
        db.ChangeTracker.Clear();

        var category = new ExpenseCategory(ownerId, "Profile group", null, CategoryColor.Blue, CategoryIcon.Home, now);
        db.ExpenseCategories.Add(category);
        db.CategoryBudgetGroups.Add(new CategoryBudgetGroup(ownerId, category.Id, BudgetGroup.Needs));
        await db.SaveChangesAsync();

        var owner = await db.Users.SingleAsync(user => user.Id == ownerId);
        db.Users.Remove(owner);
        await db.SaveChangesAsync();
        Assert.Equal(0, await db.FinancialProfiles.CountAsync(profile => profile.UserId == ownerId));
        Assert.Equal(0, await db.CategoryBudgetGroups.CountAsync(group => group.UserId == ownerId));

        var migrator = db.GetInfrastructure().GetRequiredService<IMigrator>();
        await migrator.MigrateAsync("20261201012136_AddAlerts");
        Assert.DoesNotContain(db.Database.GetAppliedMigrations(), name => name.Contains("AddFinancialProfile", StringComparison.Ordinal));
        await migrator.MigrateAsync("20261203112400_AddFinancialProfile");
        Assert.Contains(db.Database.GetAppliedMigrations(), name => name.Contains("AddFinancialProfile", StringComparison.Ordinal));
    }

    private async Task<HttpClient> FreshUser()
    {
        var client = factory.CreateClient();
        var email = $"profile-{Guid.NewGuid():N}@example.com";
        var (_, token) = await client.RegisterAndConfirmAsync(factory, email);
        return client.WithToken(token);
    }

    private async Task RemoveClaimAsync(string roleName, string permission)
    {
        using var scope = factory.Services.CreateScope();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var role = await roles.FindByNameAsync(roleName);
        var claims = await roles.GetClaimsAsync(role!);
        var claim = claims.SingleOrDefault(item => item.Type == AppPermissions.ClaimType && item.Value == permission);
        if (claim is not null)
            await roles.RemoveClaimAsync(role!, claim);
    }

    private static object Body(
        AllocationModel model,
        decimal? needs,
        decimal? wants,
        decimal? future,
        object groups)
        => new
        {
            emergencyReserveMonths = 6,
            targetSavingsRatePercent = 20,
            allocationModel = model.ToString(),
            needsPercent = needs,
            wantsPercent = wants,
            futurePercent = future,
            salaryPayday = 5,
            defaultSimulatorHorizonMonths = 12,
            defaultInvestmentAnnualRatePercent = (decimal?)null,
            privacyMode = false,
            defaultDashboardMonths = 6,
            notes = (string?)null,
            emergencyGoalId = (Guid?)null,
            categoryGroups = groups
        };
}
