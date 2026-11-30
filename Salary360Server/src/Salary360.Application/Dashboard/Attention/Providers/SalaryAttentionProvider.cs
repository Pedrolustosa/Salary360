using Salary360.Application.Common;
using Salary360.Application.Dashboard.Attention;
using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Interfaces.Persistence;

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

        var (currentYear, currentMonth) = Competence.Current(context.TimeProvider);
        var severity = context.Year == currentYear && context.Month == currentMonth
            ? AttentionSeverity.Critical
            : AttentionSeverity.Warning;

        return
        [
            new AttentionItemDto(
                "salary_missing_for_month",
                severity,
                GetOrder(),
                new Dictionary<string, object> { ["year"] = context.Year, ["month"] = context.Month },
                "salaries",
                null)
        ];
    }
}