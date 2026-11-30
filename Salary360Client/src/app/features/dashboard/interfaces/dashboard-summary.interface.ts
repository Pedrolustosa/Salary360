import { AllocationSituation } from '../enums/allocation-situation.enum';

export interface DashboardSummary {
  year: number;
  month: number;
  hasSalary: boolean;
  netAmount: number | null;
  expensesTotal: number | null;
  committedPercent: number | null;
  plannedSavings: number | null;
  freeAmount: number | null;
  allocationSituation: AllocationSituation | null;
  hasAllocation: boolean;
  investedCurrentValue: number | null;
  portfolioResult: number | null;
  outstandingBalance: number | null;
  monthInstallmentsTotal: number | null;
}