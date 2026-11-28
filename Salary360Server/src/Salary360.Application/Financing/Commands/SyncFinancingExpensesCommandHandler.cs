using Salary360.Application.Common.Exceptions;
using Salary360.Application.Expenses;
using Salary360.Application.Expenses.Interfaces;
using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Interfaces;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Financing.Commands;

public sealed class SyncFinancingExpensesCommandHandler(
    IFinancingPlanRepository planRepository,
    IExpenseRepository expenseRepository,
    IExpenseCategoryRepository categoryRepository,
    IDefaultExpenseCategoryService defaultExpenseCategories,
    IFinancingSimulator simulator,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time) : ICommandHandler<SyncFinancingExpensesCommand, SyncFinancingExpensesResultDto>
{
    public async Task<SyncFinancingExpensesResultDto> HandleAsync(
        SyncFinancingExpensesCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var plan = await planRepository.GetByIdForUserAsync(request.PlanId, userId, cancellationToken)
            ?? throw new NotFoundException("FinancingPlan", request.PlanId, "plan_not_found");

        if (plan.Status != FinancingPlanStatus.Contracted)
            throw new ConflictException("Plan is not contracted.", "plan_not_contracted");

        await defaultExpenseCategories.EnsureDefaultsAsync(userId, cancellationToken);
        var debts = await categoryRepository.GetBySystemKeyAsync(userId, "debts", cancellationToken)
            ?? throw new NotFoundException("ExpenseCategory", "debts", "category_not_found");

        var proposal = plan.GetContractedProposal();
        var extras = FinancingProposalSimulation.ToExtraInputs(plan.ExtraPayments);
        var summary = FinancingProposalSimulation.Simulate(
            simulator,
            plan,
            proposal,
            extras,
            plan.FirstInstallmentYear,
            plan.FirstInstallmentMonth);

        var now = time.GetUtcNow();
        var current = new DateOnly(now.Year, now.Month, 1);
        var limit = current.AddMonths(Expense.MaxFutureMonths);
        var existing = await expenseRepository.ListByFinancingPlanAsync(userId, plan.Id, cancellationToken);
        var byInstallment = existing
            .Where(expense => expense.InstallmentNumber is not null)
            .ToDictionary(expense => expense.InstallmentNumber!.Value);

        var created = 0;
        var updated = 0;
        var ignored = 0;
        var timestamp = now.UtcDateTime;

        foreach (var row in summary.Schedule.Schedule)
        {
            if (row.Year is null || row.Month is null)
            {
                ignored++;
                continue;
            }

            var competence = new DateOnly(row.Year.Value, row.Month.Value, 1);
            if (competence < current || competence > limit)
            {
                ignored++;
                continue;
            }

            var name = $"{plan.Name} #{row.Number}";
            if (byInstallment.TryGetValue(row.Number, out var expense))
            {
                if (expense.IsPaid || new DateOnly(expense.Year, expense.Month, 1) < current)
                {
                    ignored++;
                    continue;
                }

                if (expense.Amount != row.TotalInstallment || expense.Name != name)
                {
                    expense.UpdateSyncedInstallment(row.TotalInstallment, name, timestamp);
                    updated++;
                }
                else
                {
                    ignored++;
                }

                continue;
            }

            var monthCount = await expenseRepository.CountInMonthAsync(
                userId, row.Year.Value, row.Month.Value, cancellationToken);
            if (monthCount >= Expense.MaxPerUserPerMonth)
            {
                ignored++;
                continue;
            }

            var createdExpense = new Expense(
                userId,
                debts.Id,
                name,
                ExpenseType.Fixed,
                row.TotalInstallment,
                row.Year.Value,
                row.Month.Value,
                null,
                false,
                null,
                null,
                timestamp,
                null,
                plan.Id,
                row.Number);
            expenseRepository.Add(createdExpense);
            created++;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new SyncFinancingExpensesResultDto(created, updated, ignored);
    }
}
