using System.Text.RegularExpressions;
using Salary360.Domain.Enums;
using Salary360.Infrastructure.Email;

namespace Salary360.UnitTests.Infrastructure;

public sealed class AlertDigestEmailComposerTests
{
    private static readonly Regex MoneyPattern = new(
        @"R\$\s*\d|US\$\s*\d|\d{1,3}(?:\.\d{3})*,\d{2}",
        RegexOptions.CultureInvariant);

    [Theory]
    [InlineData("pt-BR")]
    [InlineData("en-US")]
    [InlineData("es-ES")]
    public void Compose_AllLocales_HaveSubjectBodyFragments_AndNoMoney(string language)
    {
        var composer = new AlertDigestEmailComposer();
        var counts = new Dictionary<AlertCategory, int>
        {
            [AlertCategory.Salary] = 2,
            [AlertCategory.Expenses] = 1
        };

        var content = composer.Compose(
            language,
            "Salary360",
            "https://app.test/alerts",
            "https://app.test/alerts?tab=preferences",
            counts);

        Assert.False(string.IsNullOrWhiteSpace(content.Subject));
        Assert.Contains("https://app.test/alerts?tab=preferences", content.TemplateValues["PreferencesLink"]);
        Assert.Contains("2", content.TemplateValues["CategorySummary"]);
        Assert.DoesNotMatch(
            MoneyPattern,
            string.Join(' ', content.TemplateValues.Values.Append(content.Subject)));
    }
}