import { AllocationModel } from '../enums/allocation-model';
import { BudgetGroup } from '../enums/budget-group';

export interface CategoryBudgetGroup {
  categoryId: string;
  group: BudgetGroup;
}

export interface FinancialProfile {
  isDefault: boolean;
  emergencyReserveMonths: number;
  targetSavingsRatePercent: number;
  allocationModel: AllocationModel;
  needsPercent: number;
  wantsPercent: number;
  futurePercent: number;
  salaryPayday: number;
  defaultSimulatorHorizonMonths: number;
  defaultInvestmentAnnualRatePercent: number | null;
  privacyMode: boolean;
  defaultDashboardMonths: number;
  notes: string | null;
  emergencyGoalId: string | null;
  categoryGroups: CategoryBudgetGroup[];
  updatedAtUtc: string | null;
}
