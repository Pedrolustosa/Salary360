import { AllocationModel } from '../enums/allocation-model';
import { BudgetGroup } from '../enums/budget-group';

export interface UpsertFinancialProfileRequest {
  emergencyReserveMonths: number;
  targetSavingsRatePercent: number;
  allocationModel: AllocationModel;
  needsPercent: number | null;
  wantsPercent: number | null;
  futurePercent: number | null;
  salaryPayday: number;
  defaultSimulatorHorizonMonths: number;
  defaultInvestmentAnnualRatePercent: number | null;
  privacyMode: boolean;
  defaultDashboardMonths: number;
  notes: string | null;
  emergencyGoalId: string | null;
  categoryGroups: { categoryId: string; group: BudgetGroup }[];
}
