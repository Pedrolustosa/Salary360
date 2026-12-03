using Microsoft.Extensions.Options;
using Salary360.Application.Common;
using Salary360.Application.Dashboard.Attention;
using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Financing.Interfaces;
using Salary360.Application.Settings;
using Salary360.Domain.Enums;

namespace Salary360.Application.Dashboard.Attention.Providers;

public sealed class FinancingAttentionProvider(
    IContractedFinancingSnapshotReader snapshotReader,
    IOptions<FinancingSettings> financingOptions) : IAttentionProvider
{
    public int GetOrder() => 50;

    public string GetRequiredPermission() => AppPermissions.Financing.View;

    public async Task<IReadOnlyList<AttentionItemDto>> GetAsync(
        AttentionContext context, CancellationToken cancellationToken = default)
    {
        var snapshot = await snapshotReader.GetAsync(
            context.UserId, context.Year, context.Month, cancellationToken);
        if (snapshot.ContractedPlansCount == 0)
            return [];

        var items = new List<AttentionItemDto>();
        if (snapshot.NextInstallmentsTotal > 0m)
        {
            const string code = "installment_this_month";
            items.Add(new AttentionItemDto(
                code,
                AttentionSeverity.Info,
                GetOrder(),
                new Dictionary<string, object> { ["total"] = snapshot.NextInstallmentsTotal },
                $"{code}:{context.Year}-{context.Month:D2}",
                AlertCategory.Financing,
                "financing",
                null));
        }

        var limit = financingOptions.Value.RecommendedIncomeCommitmentPercent;
        if (snapshot.PercentOfNetSalary is > 0m && snapshot.PercentOfNetSalary > limit)
        {
            const string code = "installment_above_limit";
            items.Add(new AttentionItemDto(
                code,
                AttentionSeverity.Warning,
                GetOrder(),
                new Dictionary<string, object>
                {
                    ["percent"] = snapshot.PercentOfNetSalary.Value,
                    ["limit"] = limit
                },
                $"{code}:{context.Year}-{context.Month:D2}",
                AlertCategory.Financing,
                "financing",
                null));
        }

        return items;
    }
}