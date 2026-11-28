using FluentValidation;
using Microsoft.Extensions.Options;
using Salary360.Application.Settings;

namespace Salary360.Application.Financing.Commands;

public sealed class UpdateFinancingPlanCommandValidator : AbstractValidator<UpdateFinancingPlanCommand>
{
    public UpdateFinancingPlanCommandValidator(IOptions<FinancingSettings> financingOptions)
    {
        RuleFor(x => x.Id).NotEmpty().WithErrorCode("required");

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
