import { AllocationSituation } from '../enums/allocation-situation.enum';
import { UpcomingItemKind } from '../enums/upcoming-item-kind.enum';
import { DashboardAllocationTotals } from '../interfaces/dashboard-allocation-totals.interface';
import { DashboardFinancing } from '../interfaces/dashboard-financing.interface';
import { DashboardFinancingPlanItem } from '../interfaces/dashboard-financing-plan-item.interface';
import { DashboardGoalsOverview } from '../interfaces/dashboard-goals-overview.interface';
import { DashboardInvestments } from '../interfaces/dashboard-investments.interface';
import { DashboardSummary } from '../interfaces/dashboard-summary.interface';
import { DashboardUpcoming } from '../interfaces/dashboard-upcoming.interface';
import { DashboardUpcomingItem } from '../interfaces/dashboard-upcoming-item.interface';
import { ProfileIndicators } from '../../financial-profile/interfaces/profile-indicators.interface';

export function createSummary(overrides: Partial<DashboardSummary> = {}): DashboardSummary {
  return {
    year: 2026,
    month: 11,
    hasSalary: true,
    netAmount: 5000,
    expensesTotal: 3500,
    committedPercent: 70,
    plannedSavings: 500,
    freeAmount: 1000,
    allocationSituation: AllocationSituation.Balanced,
    hasAllocation: true,
    investedCurrentValue: null,
    portfolioResult: null,
    outstandingBalance: null,
    monthInstallmentsTotal: null,
    ...overrides,
  };
}

export function createAllocationTotals(
  overrides: Partial<DashboardAllocationTotals> = {},
): DashboardAllocationTotals {
  return {
    totalReserve: 800,
    totalInvestment: 700,
    totalAllocated: 1500,
    ...overrides,
  };
}

export function createFinancingPlan(
  overrides: Partial<DashboardFinancingPlanItem> = {},
): DashboardFinancingPlanItem {
  return {
    planId: 'plan-1',
    name: 'Home loan',
    outstandingBalance: 3000,
    currentMonthInstallment: 450,
    nextInstallmentYear: 2026,
    nextInstallmentMonth: 12,
    percentOfNet: 9,
    ...overrides,
  };
}

export function createFinancing(overrides: Partial<DashboardFinancing> = {}): DashboardFinancing {
  return {
    totalOutstandingBalance: 3000,
    monthInstallmentsTotal: 450,
    percentOfNetSalary: 9,
    plans: [createFinancingPlan()],
    ...overrides,
  };
}

export function createInvestments(overrides: Partial<DashboardInvestments> = {}): DashboardInvestments {
  return {
    totalCurrentValue: 10000,
    totalNetInvested: 9000,
    totalResult: 1000,
    returnPercent: 11.11,
    isEstimatedFromCost: false,
    byClass: [
      { key: 'Stocks', value: 6000, sharePercent: 60 },
      { key: 'FixedIncome', value: 4000, sharePercent: 40 },
    ],
    ...overrides,
  };
}

export function createGoalsOverview(
  overrides: Partial<DashboardGoalsOverview> = {},
): DashboardGoalsOverview {
  return {
    totalSaved: 2000,
    ...overrides,
  };
}

export function createUpcomingItem(
  overrides: Partial<DashboardUpcomingItem> = {},
): DashboardUpcomingItem {
  return {
    kind: UpcomingItemKind.Expense,
    name: 'Rent',
    categoryName: 'Housing',
    dueYear: 2026,
    dueMonth: 12,
    dueDay: 5,
    amount: 1500,
    isOverdue: false,
    expenseId: 'expense-1',
    financingPlanId: null,
    ...overrides,
  };
}

export function createUpcoming(overrides: Partial<DashboardUpcoming> = {}): DashboardUpcoming {
  return {
    items: [
      createUpcomingItem({ isOverdue: true, name: 'Overdue bill', amount: 200 }),
      createUpcomingItem({
        kind: UpcomingItemKind.FinancingInstallment,
        name: 'Car installment',
        categoryName: null,
        dueDay: null,
        amount: 450,
        expenseId: null,
        financingPlanId: 'plan-1',
      }),
    ],
    ...overrides,
  };
}

export function createProfileIndicators(
  overrides: Partial<ProfileIndicators> = {},
): ProfileIndicators {
  return {
    year: 2026,
    month: 11,
    isDefault: false,
    emergencyReserve: {
      state: 'Ready',
      actual: 4,
      target: 6,
      status: 'Below',
    },
    savingsRate: {
      state: 'Ready',
      actual: 0.2,
      target: 0.2,
      status: 'OnTarget',
    },
    budgetAdherence: {
      state: 'Ready',
      groups: [],
      unclassifiedCategoryIds: [],
    },
    omittedIndicators: [],
    ...overrides,
  };
}
