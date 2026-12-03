using Salary360.Application.Common;
using Salary360.Application.Dashboard.Attention;
using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Enums;

namespace Salary360.Application.Dashboard.Attention.Providers;

public sealed class SalaryAttentionProvider(ISalaryRecordRepository salaryRepository) : IAttentionProvider
{
    public int GetOrder() => 10;

    public string GetRequiredPermission() => AppPermissions.Salaries.View;

    public async Task<IReadOnlyList<AttentionItemDto>> GetAsync(
        AttentionContext context, CancellationToken cancellationToken = default)
    {
        var salary = await salaryRepository.GetByCompetenceAsync(
            context.UserId, context.Year, context.Month, cancellationToken);
        if (salary is not null)
            return [];

        const string code = "salary_missing_for_month";
        if (AttentionAlertsWait.ShouldDefer(context, code))
            return [];

        var (currentYear, currentMonth) = Competence.Current(context.TimeProvider);
        var severity = context.Year == currentYear && context.Month == currentMonth
            ? AttentionSeverity.Critical
            : AttentionSeverity.Warning;
        var referenceKey = $"{code}:{context.Year}-{context.Month:D2}";

        return
        [
            new AttentionItemDto(
                code,
                severity,
                GetOrder(),
                new Dictionary<string, object> { ["year"] = context.Year, ["month"] = context.Month },
                referenceKey,
                AlertCategory.Salary,
                "salaries",
                null)
        ];
    }
}