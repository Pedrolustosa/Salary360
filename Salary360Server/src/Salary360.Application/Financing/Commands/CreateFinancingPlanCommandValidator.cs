using FluentValidation;
using Microsoft.Extensions.Options;
using Salary360.Application.Settings;

namespace Salary360.Application.Financing.Commands;

public sealed class CreateFinancingPlanCommandValidator : AbstractValidator<CreateFinancingPlanCommand>
{
    public CreateFinancingPlanCommandValidator(IOptions<FinancingSettings> financingOptions)
    {
        var settings = financingOptions.Value;
        FinancingCommandRules.ApplyPlanShared(
            this,
            x => x.Name,
            x => x.AssetType,
            x => x.AssetValue,
            x => x.DownPayment,
            x => x.TermMonths,
            x => x.Notes,
            settings);
    }
}
