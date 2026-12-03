using System.Text;
using Salary360.Domain.Enums;

namespace Salary360.Infrastructure.Email;

public sealed class AlertDigestEmailComposer
{
    public AlertDigestEmailContent Compose(
        string language,
        string projectName,
        string alertsUrl,
        string preferencesUrl,
        IReadOnlyDictionary<AlertCategory, int> countsByCategory)
    {
        var lang = NormalizeLanguage(language);
        return lang switch
        {
            "en-US" => ComposeEn(projectName, alertsUrl, preferencesUrl, countsByCategory),
            "es-ES" => ComposeEs(projectName, alertsUrl, preferencesUrl, countsByCategory),
            _ => ComposePt(projectName, alertsUrl, preferencesUrl, countsByCategory)
        };
    }

    private static string NormalizeLanguage(string? language)
    {
        if (string.IsNullOrWhiteSpace(language))
            return "pt-BR";

        var trimmed = language.Trim();
        return trimmed switch
        {
            "en" or "en-US" => "en-US",
            "es" or "es-ES" => "es-ES",
            "pt" or "pt-BR" => "pt-BR",
            _ => trimmed.Length >= 5 ? trimmed : "pt-BR"
        };
    }

    private static AlertDigestEmailContent ComposePt(
        string projectName,
        string alertsUrl,
        string preferencesUrl,
        IReadOnlyDictionary<AlertCategory, int> counts)
        => new(
            Subject: $"Seu resumo diário de alertas — {projectName}",
            TemplateValues: BuildValues(
                htmlLang: "pt-BR",
                projectName,
                greeting: "Olá!",
                intro: "Estes são os alertas que merecem sua atenção hoje, agrupados por área:",
                actionMessage: "Acesse o painel de alertas para revisar os detalhes e decidir o que fazer em cada caso.",
                viewAlertsButton: "Ver alertas",
                preferencesHint: "Você pode ajustar notificações por e-mail e categorias em",
                preferencesLinkText: "preferências de alertas",
                footer: "Este e-mail contém apenas contagens por área — sem valores ou nomes de instituições.",
                alertsUrl,
                preferencesUrl,
                counts,
                CategoryNamePt));

    private static AlertDigestEmailContent ComposeEn(
        string projectName,
        string alertsUrl,
        string preferencesUrl,
        IReadOnlyDictionary<AlertCategory, int> counts)
        => new(
            Subject: $"Your daily alerts summary — {projectName}",
            TemplateValues: BuildValues(
                htmlLang: "en-US",
                projectName,
                greeting: "Hello!",
                intro: "Here are the alerts that need your attention today, grouped by area:",
                actionMessage: "Open the alerts dashboard to review details and decide what to do next.",
                viewAlertsButton: "View alerts",
                preferencesHint: "You can adjust e-mail notifications and categories in",
                preferencesLinkText: "alert preferences",
                footer: "This e-mail only includes counts by area — no amounts or institution names.",
                alertsUrl,
                preferencesUrl,
                counts,
                CategoryNameEn));

    private static AlertDigestEmailContent ComposeEs(
        string projectName,
        string alertsUrl,
        string preferencesUrl,
        IReadOnlyDictionary<AlertCategory, int> counts)
        => new(
            Subject: $"Su resumen diario de alertas — {projectName}",
            TemplateValues: BuildValues(
                htmlLang: "es-ES",
                projectName,
                greeting: "¡Hola!",
                intro: "Estos son los alertas que requieren su atención hoy, agrupados por área:",
                actionMessage: "Abra el panel de alertas para revisar los detalles y decidir qué hacer.",
                viewAlertsButton: "Ver alertas",
                preferencesHint: "Puede ajustar las notificaciones por correo y las categorías en",
                preferencesLinkText: "preferencias de alertas",
                footer: "Este correo solo incluye recuentos por área — sin montos ni nombres de instituciones.",
                alertsUrl,
                preferencesUrl,
                counts,
                CategoryNameEs));

    private static Dictionary<string, string> BuildValues(
        string htmlLang,
        string projectName,
        string greeting,
        string intro,
        string actionMessage,
        string viewAlertsButton,
        string preferencesHint,
        string preferencesLinkText,
        string footer,
        string alertsUrl,
        string preferencesUrl,
        IReadOnlyDictionary<AlertCategory, int> counts,
        Func<AlertCategory, string> categoryName)
    {
        var rows = new StringBuilder();
        foreach (var (category, count) in counts.OrderBy(pair => pair.Key))
        {
            if (rows.Length > 0)
                rows.AppendLine();
            rows.Append("• ")
                .Append(categoryName(category))
                .Append(": ")
                .Append(count);
        }

        return new Dictionary<string, string>
        {
            ["HtmlLang"] = htmlLang,
            ["ProjectName"] = projectName,
            ["Greeting"] = greeting,
            ["Intro"] = intro,
            ["CategorySummary"] = rows.ToString(),
            ["ActionMessage"] = actionMessage,
            ["ViewAlertsButton"] = viewAlertsButton,
            ["AlertsLink"] = alertsUrl,
            ["PreferencesHint"] = preferencesHint,
            ["PreferencesLinkText"] = preferencesLinkText,
            ["PreferencesLink"] = preferencesUrl,
            ["FooterMessage"] = footer
        };
    }

    private static string CategoryNamePt(AlertCategory category) => category switch
    {
        AlertCategory.Salary => "Salário",
        AlertCategory.Allocation => "Alocação",
        AlertCategory.Expenses => "Despesas",
        AlertCategory.Goals => "Metas",
        AlertCategory.Financing => "Financiamentos",
        AlertCategory.Investments => "Investimentos",
        _ => category.ToString()
    };

    private static string CategoryNameEn(AlertCategory category) => category switch
    {
        AlertCategory.Salary => "Salary",
        AlertCategory.Allocation => "Allocation",
        AlertCategory.Expenses => "Expenses",
        AlertCategory.Goals => "Goals",
        AlertCategory.Financing => "Financing",
        AlertCategory.Investments => "Investments",
        _ => category.ToString()
    };

    private static string CategoryNameEs(AlertCategory category) => category switch
    {
        AlertCategory.Salary => "Salario",
        AlertCategory.Allocation => "Asignación",
        AlertCategory.Expenses => "Gastos",
        AlertCategory.Goals => "Metas",
        AlertCategory.Financing => "Financiación",
        AlertCategory.Investments => "Inversiones",
        _ => category.ToString()
    };
}

public sealed record AlertDigestEmailContent(string Subject, IReadOnlyDictionary<string, string> TemplateValues);