using FluentValidation;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.Application.Profile.Commands;

public sealed class UpsertFinancialProfileCommandValidator : AbstractValidator<UpsertFinancialProfileCommand>
{
    public UpsertFinancialProfileCommandValidator()
    {
        RuleFor(command => command.EmergencyReserveMonths)
            .InclusiveBetween(FinancialProfile.MinEmergencyReserveMonths, FinancialProfile.MaxEmergencyReserveMonths)
            .WithErrorCode("out_of_range");
        RuleFor(command => command.TargetSavingsRatePercent)
            .InclusiveBetween(FinancialProfile.MinSavingsRatePercent, FinancialProfile.MaxSavingsRatePercent)
            .WithErrorCode("out_of_range");
        RuleFor(command => command.AllocationModel).IsInEnum().WithErrorCode("invalid_allocation_model");
        RuleFor(command => command.SalaryPayday)
            .InclusiveBetween(FinancialProfile.MinPayday, FinancialProfile.MaxPayday)
            .WithErrorCode("invalid_payday");
        RuleFor(command => command.DefaultSimulatorHorizonMonths)
            .InclusiveBetween(FinancialProfile.MinHorizonMonths, FinancialProfile.MaxHorizonMonths)
            .WithErrorCode("out_of_range");
        RuleFor(command => command.DefaultInvestmentAnnualRatePercent)
            .InclusiveBetween(FinancialProfile.MinAnnualRatePercent, FinancialProfile.MaxAnnualRatePercent)
            .When(command => command.DefaultInvestmentAnnualRatePercent.HasValue)
            .WithErrorCode("out_of_range");
        RuleFor(command => command.DefaultDashboardMonths)
            .Must(months => FinancialProfile.AllowedDashboardMonths.Contains(months))
            .WithErrorCode("invalid_dashboard_months");
        RuleFor(command => command.Notes)
            .MaximumLength(FinancialProfile.MaxNotesLength)
            .WithErrorCode("notes_too_long");
        RuleFor(command => command.CategoryGroups)
            .NotNull()
            .WithErrorCode("required");
        RuleFor(command => command.CategoryGroups)
            .Must(groups => groups.Select(group => group.CategoryId).Distinct().Count() == groups.Count)
            .When(command => command.CategoryGroups is not null)
            .WithErrorCode("duplicate_category");
        RuleForEach(command => command.CategoryGroups)
            .ChildRules(group =>
            {
                group.RuleFor(item => item.CategoryId).NotEmpty().WithErrorCode("required");
                group.RuleFor(item => item.Group)
                    .Must(value => value is BudgetGroup.Needs or BudgetGroup.Wants)
                    .WithErrorCode("out_of_range");
            });

        When(command => command.AllocationModel == AllocationModel.Custom, () =>
        {
            RuleFor(command => command.NeedsPercent).NotNull().WithErrorCode("required");
            RuleFor(command => command.WantsPercent).NotNull().WithErrorCode("required");
            RuleFor(command => command.FuturePercent).NotNull().WithErrorCode("required");
            RuleFor(command => command.NeedsPercent)
                .InclusiveBetween(0, 100)
                .When(command => command.NeedsPercent.HasValue)
                .WithErrorCode("out_of_range");
            RuleFor(command => command.WantsPercent)
                .InclusiveBetween(0, 100)
                .When(command => command.WantsPercent.HasValue)
                .WithErrorCode("out_of_range");
            RuleFor(command => command.FuturePercent)
                .InclusiveBetween(0, 100)
                .When(command => command.FuturePercent.HasValue)
                .WithErrorCode("out_of_range");
            RuleFor(command => command.NeedsPercent)
                .Must((command, _) => command.NeedsPercent.HasValue
                    && command.WantsPercent.HasValue
                    && command.FuturePercent.HasValue
                    && FinancialProfile.PercentsSumTo100(
                        command.NeedsPercent.Value,
                        command.WantsPercent.Value,
                        command.FuturePercent.Value))
                .When(command => command.NeedsPercent.HasValue && command.WantsPercent.HasValue && command.FuturePercent.HasValue)
                .WithErrorCode("percents_must_sum_100");
        });
    }
}
