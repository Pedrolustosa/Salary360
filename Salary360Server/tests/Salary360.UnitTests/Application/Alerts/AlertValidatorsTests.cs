using Salary360.Application.Alerts.Commands;
using Salary360.Application.Alerts.Queries;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Alerts;

public sealed class AlertValidatorsTests
{
    [Theory]
    [InlineData(1, true)]
    [InlineData(3, true)]
    [InlineData(7, true)]
    [InlineData(30, true)]
    [InlineData(2, false)]
    [InlineData(0, false)]
  public void SnoozeValidator_AllowsPresetDays(int days, bool valid)
    {
        var validator = new SnoozeAlertCommandValidator();
        var result = validator.Validate(new SnoozeAlertCommand(Guid.NewGuid(), days));
        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public void ListAlertsValidator_RejectsInvalidPaging()
    {
        var validator = new ListAlertsQueryValidator();
        Assert.False(validator.Validate(new ListAlertsQuery(null, null, null, false, 0, 20)).IsValid);
        Assert.False(validator.Validate(new ListAlertsQuery(null, null, null, false, 1, 0)).IsValid);
        Assert.False(validator.Validate(new ListAlertsQuery(null, null, null, false, 1, 51)).IsValid);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(15, true)]
    [InlineData(16, false)]
    public void SavePreferencesValidator_LeadDays(int leadDays, bool valid)
    {
        var validator = new SaveAlertPreferencesCommandValidator();
        var result = validator.Validate(new SaveAlertPreferencesCommand(
            true, false, AlertSeverity.Warning, AlertCategories.All, leadDays, "pt-BR"));
        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public void SavePreferencesValidator_AcceptsCategoryCombinations()
    {
        var validator = new SaveAlertPreferencesCommandValidator();
        var allowed = validator.Validate(new SaveAlertPreferencesCommand(
            true, false, AlertSeverity.Info, AlertCategories.Salary | AlertCategories.Expenses, 3, "en-US"));
        var rejected = validator.Validate(new SaveAlertPreferencesCommand(
            true, false, AlertSeverity.Warning, (AlertCategories)(1 << 10), 3, "pt-BR"));

        Assert.True(allowed.IsValid);
        Assert.False(rejected.IsValid);
        Assert.Contains(rejected.Errors, error => error.ErrorCode == "invalid_category");
    }

    [Theory]
    [InlineData("pt-BR", true)]
    [InlineData("en-US", true)]
    [InlineData("es-ES", true)]
    [InlineData("fr-FR", false)]
    public void SavePreferencesValidator_Language(string language, bool valid)
    {
        var validator = new SaveAlertPreferencesCommandValidator();
        var result = validator.Validate(new SaveAlertPreferencesCommand(
            true, false, AlertSeverity.Warning, AlertCategories.All, 3, language));
        Assert.Equal(valid, result.IsValid);
    }
}