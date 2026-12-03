import { BudgetGroup } from '../enums/budget-group';
import { IndicatorState } from '../enums/indicator-state';
import { TargetStatus } from '../enums/target-status';

export interface LevelIndicator {
  state: IndicatorState;
  actual: number | null;
  target: number | null;
  status: TargetStatus | null;
}

export interface GroupAdherence {
  group: BudgetGroup;
  targetPercent: number;
  actualPercent: number | null;
  differencePoints: number | null;
  status: TargetStatus | null;
}

export interface Adherence {
  state: IndicatorState;
  groups: GroupAdherence[];
  unclassifiedCategoryIds: string[];
}

export interface ProfileIndicators {
  year: number;
  month: number;
  isDefault: boolean;
  emergencyReserve: LevelIndicator | null;
  savingsRate: LevelIndicator | null;
  budgetAdherence: Adherence | null;
  omittedIndicators: string[];
}
